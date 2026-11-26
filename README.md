# Exercise: Clean Up the Bakery's Names (SQL Server)

Exercise SQL for the lesson **Exercise: Clean Up the Bakery's Names (SQL Server)** in SQL Server Standards: Naming Conventions on [ask-codey.com](https://www.ask-codey.com).

Maple Street Bakery's database script works, but three people wrote it and almost every name breaks the bakery's naming standard. You'll rename every table, column, constraint, index, procedure and parameter in `Bakery.sql` to the standard below. A check query and tests tell you when every name passes.

## Before you start

You need SQL Server on your own computer (`localhost`), SQL Server Management Studio (SSMS) and the .NET SDK, which runs the tests. If you don't have them yet, install them in a terminal:

```bash
winget install -e --id Microsoft.SQLServer.2025.Developer --interactive
winget install -e --id Microsoft.SQLServerManagementStudio.22
winget install -e --id Microsoft.DotNet.SDK.10
```

Then, in SSMS, connect to `localhost` and make an empty database to work in: right-click **Databases**, choose **New Database...**, name it `MapleStreetBakery` and click **OK**.

## What's here

- `Bakery.sql`: the bakery's tables, index, procedure and sample rows, with tangled names. For you to finish.
- `NameCheck.sql`: the bakery's naming check, built from the queries in the lesson *Checking Names in SQL Server*. Every row it returns is a name that breaks the standard. Ready to use.
- `BakeryNames.Tests`: tests that build a new database of their own, run your `Bakery.sql` in it, run `NameCheck.sql`, and then reach every table, column, constraint, index and the procedure by its new name. They delete that database when they finish, so `MapleStreetBakery` is never touched. You don't need to change these.

## The standard

These are the bakery's rules: the course's common practice, and Microsoft's own warning about `sp_`.

1. **Tables:** PascalCase, singular, whole words, no prefix such as `tbl`, in the `dbo` schema. A table's name is never a reserved word: the order table is `CustomerOrder`.
2. **Columns:** PascalCase, whole words: `Quantity`, not `Qty`.
3. **A table's key column:** the table's name and `Id`: `CustomerId`. Not `ID`, and not `customer_id`.
4. **A foreign key column:** the same name as the key it points to.
5. **A true-or-false column:** `Is` and the question: `IsPaid`.
6. **Every constraint and index has a name you chose:**

   | Kind | Name |
   |---|---|
   | Primary key | `PK_` and the table: `PK_Customer` |
   | Foreign key | `FK_`, the table, `_`, and the table it points to: `FK_CustomerOrder_Customer` |
   | Unique | `UQ_`, the table, `_`, and the column: `UQ_Customer_Email` |
   | Default | `DF_`, the table, `_`, and the column |
   | Check | `CK_`, the table, `_`, and the column |
   | Index | `IX_`, the table, `_`, and the column |

7. **The procedure:** a verb first, in PascalCase, with `dbo.` written, and never `sp_`. Its parameter is `@` and the name of the column it matches.

## Every name in plain words

The words each name should be made from. Keep the columns, types, rules and sample rows exactly as they are; change only the names.

| In `Bakery.sql` now | What it is | Its words |
|---|---|---|
| `tblCustomers` | the customer table | customer |
| `customer_id` | its key | customer id |
| `first_name` | the customer's first name | first name |
| `EMAIL` | the customer's email address | email |
| `[Order]` | the order table | customer order |
| `ID` | its key | customer order id |
| `CustID` | the customer the order belongs to | customer id |
| `Paid` | whether the order is paid | is paid |
| `order_lines` | the order-line table | order line |
| `LineID` | its key | order line id |
| `OrderID` | the order the line belongs to | customer order id |
| `Product` | what was ordered | product (already right) |
| `Qty` | how many | quantity |
| `unit_price` | the price of one | unit price |
| `idx_lines` | the index on the order the line belongs to | rule 6 |
| the constraints with no name | every `PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE`, `DEFAULT` and `CHECK` | rule 6 |
| `sp_PayOrder` | the procedure that marks an order paid | mark order paid |
| `@id` | its parameter: the order to mark | customer order id |

**An example, worked through:** the customer table becomes

```sql
CREATE TABLE dbo.Customer (
    CustomerId INT NOT NULL CONSTRAINT PK_Customer PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(255) NOT NULL CONSTRAINT UQ_Customer_Email UNIQUE
);
```

and its `INSERT` names the new columns: `INSERT INTO dbo.Customer (CustomerId, FirstName, Email)`.

## Run it

In SSMS, open `Bakery.sql`, choose **MapleStreetBakery** in the database drop-down, and run it with **F5**. Then open `NameCheck.sql` and run it the same way.

To run `Bakery.sql` again after a change, delete what the last run made first: right-click **MapleStreetBakery**, choose **Delete**, tick **Close existing connections**, click **OK**, and make the empty database again.

## Check your work

You're done when both of these are true:

1. `NameCheck.sql` returns no rows.
2. Every test passes. Open a terminal in this folder and run:

   ```bash
   dotnet test BakeryNames.Tests
   ```

At first 11 of the 12 tests fail: that is expected (the one that passes checks that the script runs). Each name you fix turns more of them green. A failing test's message says which name it looked for, and the name check's message lists every name it still finds. The tests use the SQL Server on `localhost`; to use another one, set the `BAKERY_SERVER` environment variable to its connection string.

## Tips

- Fix the tables and columns first. `NameCheck.sql`'s **ShouldBe** column works out a constraint's name from the table and column names as they are now, so it reads right once those are right.
- A renamed column must change everywhere it's used: in its table, in a `REFERENCES`, in the index, in the procedure and in the `INSERT`s. Your editor's **Find and Replace** helps, one name at a time; check each match before you replace it.
- Give a constraint its name with the `CONSTRAINT` keyword right before it: `CONSTRAINT PK_Customer PRIMARY KEY`.
- Square brackets around `[Order]` were only needed because `ORDER` is a reserved word. `CustomerOrder` needs none.

## Hand it in

When it works, push your solution to a public repo of your own on GitHub, then paste that repo's address into **Submit your exercise** on the lesson page at [ask-codey.com](https://www.ask-codey.com). That's what completes the lesson. The lesson page shows the Git commands, step by step.
