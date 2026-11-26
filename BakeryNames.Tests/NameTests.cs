using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace BakeryNames.Tests;

// Builds a brand-new, empty database on your SQL Server, runs your Bakery.sql in it, then checks every name:
// first with NameCheck.sql, then by reaching each table, column, constraint, index and the procedure by the
// name the standard gives it. The database is deleted when the tests finish, so your MapleStreetBakery
// database is never touched. You don't need to change this file.
[TestClass]
public sealed class NameTests
{
    // The BAKERY_SERVER environment variable, if set, points the tests at another SQL Server.
    private static readonly string serverConnection =
        Environment.GetEnvironmentVariable("BAKERY_SERVER")
        ?? "Server=localhost;Integrated Security=True;TrustServerCertificate=True";

    private static readonly string database = "BakeryNamesCheck_" + Guid.NewGuid().ToString("N")[..8];
    private static string? scriptError;

    [ClassInitialize]
    public static void BuildTheBakery(TestContext context)
    {
        Execute(serverConnection, $"CREATE DATABASE [{database}];");
        string sql = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Scripts", "Bakery.sql"));
        string[] batches = Regex.Split(sql, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
        for (int i = 0; i < batches.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(batches[i])) continue;
            try
            {
                Execute(DatabaseConnection(), batches[i]);
            }
            catch (SqlException error)
            {
                scriptError = $"Bakery.sql stopped in part {i + 1} (the parts are split by GO): {error.Message}";
                return;
            }
        }
    }

    [ClassCleanup]
    public static void DeleteTheBakery()
    {
        SqlConnection.ClearAllPools();
        Execute(serverConnection,
            $"IF DB_ID('{database}') IS NOT NULL BEGIN ALTER DATABASE [{database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{database}]; END;");
    }

    private static string DatabaseConnection() =>
        new SqlConnectionStringBuilder(serverConnection) { InitialCatalog = database }.ConnectionString;

    private static void Execute(string connectionString, string sql)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        command.ExecuteNonQuery();
    }

    // Runs a query in the test database and returns its rows.
    // A query that names something your script doesn't have yet fails the test with SQL Server's own words.
    private static DataTable Query(string sql)
    {
        try
        {
            using var connection = new SqlConnection(DatabaseConnection());
            connection.Open();
            using var command = new SqlCommand(sql, connection);
            var result = new DataTable();
            using var reader = command.ExecuteReader();
            result.Load(reader);
            return result;
        }
        catch (SqlException error)
        {
            Assert.Fail($"The test ran: {sql} and SQL Server said: {error.Message} Check the names in that line against the README.");
            throw;
        }
    }

    private static void ScriptRan() =>
        Assert.IsNull(scriptError, scriptError + " Fix that first: run Bakery.sql in SSMS and read the error.");

    // The names in one column of a query's rows, sorted, so a test can compare them with the names it expects.
    private static string Names(string sql) =>
        string.Join(", ", Query(sql).Rows.Cast<DataRow>().Select(row => row[0].ToString()).Order(StringComparer.Ordinal));

    private static string Columns(string table) =>
        Names($"SELECT name FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.{table}')");

    // The name of a constraint of one type ('PK', 'UQ', 'F', 'D', 'C') if it exists, exactly as written.
    private static void HasConstraint(string name, string type, string what)
    {
        DataTable found = Query(
            $"SELECT name FROM sys.objects WHERE name COLLATE Latin1_General_BIN = N'{name}' AND type = '{type}'");
        Assert.AreEqual(1, found.Rows.Count, $"No {what} named {name} yet. Name it with CONSTRAINT {name}.");
    }

    [TestMethod]
    public void BakeryScript_RunsWithoutErrors()
    {
        ScriptRan();
    }

    [TestMethod]
    public void NameCheck_FindsNoNamesThatBreakTheStandard()
    {
        ScriptRan();
        DataTable problems = Query(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Scripts", "NameCheck.sql")));
        string list = string.Join("; ", problems.Rows.Cast<DataRow>().Select(row =>
            $"{row["Kind"]} {row["Name"]}" + (row["ShouldBe"].ToString() == "" ? "" : $" (should be {row["ShouldBe"]})")));
        Assert.AreEqual(0, problems.Rows.Count, $"NameCheck.sql still finds {problems.Rows.Count} name(s): {list}");
    }

    [TestMethod]
    public void Tables_AreCustomerCustomerOrderAndOrderLine()
    {
        ScriptRan();
        Assert.AreEqual("Customer, CustomerOrder, OrderLine",
            Names("SELECT name FROM sys.tables WHERE SCHEMA_NAME(schema_id) = 'dbo'"),
            "The three tables in dbo are Customer, CustomerOrder and OrderLine: singular, PascalCase, no prefix.");
    }

    [TestMethod]
    public void CustomerTable_HasCustomerIdFirstNameAndEmail()
    {
        ScriptRan();
        Assert.AreEqual("CustomerId, Email, FirstName", Columns("Customer"),
            "Customer's columns are CustomerId, FirstName and Email.");
    }

    [TestMethod]
    public void CustomerOrderTable_HasCustomerOrderIdCustomerIdAndIsPaid()
    {
        ScriptRan();
        Assert.AreEqual("CustomerId, CustomerOrderId, IsPaid", Columns("CustomerOrder"),
            "CustomerOrder's columns are CustomerOrderId, CustomerId (the same name as the key it points to) and IsPaid.");
    }

    [TestMethod]
    public void OrderLineTable_HasOrderLineIdCustomerOrderIdProductQuantityAndUnitPrice()
    {
        ScriptRan();
        Assert.AreEqual("CustomerOrderId, OrderLineId, Product, Quantity, UnitPrice", Columns("OrderLine"),
            "OrderLine's columns are OrderLineId, CustomerOrderId, Product, Quantity and UnitPrice.");
    }

    [TestMethod]
    public void PrimaryKeys_ArePK_Customer_PK_CustomerOrder_And_PK_OrderLine()
    {
        ScriptRan();
        HasConstraint("PK_Customer", "PK", "primary key");
        HasConstraint("PK_CustomerOrder", "PK", "primary key");
        HasConstraint("PK_OrderLine", "PK", "primary key");
    }

    [TestMethod]
    public void ForeignKeys_AreFK_CustomerOrder_Customer_And_FK_OrderLine_CustomerOrder()
    {
        ScriptRan();
        HasConstraint("FK_CustomerOrder_Customer", "F", "foreign key");
        HasConstraint("FK_OrderLine_CustomerOrder", "F", "foreign key");
    }

    [TestMethod]
    public void OtherConstraints_AreUQ_Customer_Email_DF_CustomerOrder_IsPaid_And_CK_OrderLine_Quantity()
    {
        ScriptRan();
        HasConstraint("UQ_Customer_Email", "UQ", "unique constraint");
        HasConstraint("DF_CustomerOrder_IsPaid", "D", "default");
        HasConstraint("CK_OrderLine_Quantity", "C", "check constraint");
    }

    [TestMethod]
    public void Index_IsIX_OrderLine_CustomerOrderId()
    {
        ScriptRan();
        Assert.AreEqual("IX_OrderLine_CustomerOrderId",
            Names("SELECT name FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.OrderLine') AND is_primary_key = 0 AND name IS NOT NULL"),
            "OrderLine's one index, on CustomerOrderId, is named IX_OrderLine_CustomerOrderId.");
    }

    [TestMethod]
    public void Procedure_MarkOrderPaid_WithCustomerOrderId2_MarksOrder2Paid()
    {
        ScriptRan();
        Assert.AreEqual("@CustomerOrderId",
            Names("SELECT name FROM sys.parameters WHERE object_id = OBJECT_ID(N'dbo.MarkOrderPaid')"),
            "The procedure is dbo.MarkOrderPaid, with one parameter, @CustomerOrderId.");
        try
        {
            Execute(DatabaseConnection(), "EXEC dbo.MarkOrderPaid @CustomerOrderId = 2;");
        }
        catch (SqlException error)
        {
            Assert.Fail($"EXEC dbo.MarkOrderPaid @CustomerOrderId = 2 didn't run. SQL Server said: {error.Message}");
        }
        Assert.AreEqual("True", Query("SELECT IsPaid FROM dbo.CustomerOrder WHERE CustomerOrderId = 2").Rows[0][0].ToString(),
            "EXEC dbo.MarkOrderPaid @CustomerOrderId = 2 sets order 2's IsPaid to 1.");
    }

    [TestMethod]
    public void SampleRows_Order1LinesByTheNewNames_Total13()
    {
        ScriptRan();
        DataTable total = Query("SELECT SUM(Quantity * UnitPrice) FROM dbo.OrderLine WHERE CustomerOrderId = 1");
        Assert.AreEqual(13.00m, (decimal)total.Rows[0][0],
            "Order 1's lines (4 blueberry muffins at 3.25) total 13.00. Keep the sample rows as they are.");
    }
}
