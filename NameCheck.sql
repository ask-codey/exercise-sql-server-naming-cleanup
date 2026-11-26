-- The bakery's naming check, built from the queries in the lesson Checking Names in SQL Server.
-- Run it in SSMS in your MapleStreetBakery database after you run Bakery.sql.
-- Every row it returns is a name that breaks the standard: Kind says what it is, Name is its name now, and
-- ShouldBe is the name the standard gives it, where the check can work that out. No rows means every name passes.
-- You don't need to change this file.

-- Tables: start with a capital, no underscores.
SELECT N'table' AS Kind, TABLE_NAME AS Name, N'' AS ShouldBe
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
  AND (TABLE_NAME LIKE '%!_%' ESCAPE '!'
       OR LEFT(TABLE_NAME, 1) COLLATE Latin1_General_BIN = LOWER(LEFT(TABLE_NAME, 1)))

UNION ALL

-- Columns: start with a capital, no underscores, and Id rather than ID.
SELECT N'column', TABLE_NAME + N'.' + COLUMN_NAME, N''
FROM INFORMATION_SCHEMA.COLUMNS
WHERE COLUMN_NAME LIKE '%!_%' ESCAPE '!'
   OR LEFT(COLUMN_NAME, 1) COLLATE Latin1_General_BIN = LOWER(LEFT(COLUMN_NAME, 1))
   OR COLUMN_NAME COLLATE Latin1_General_BIN LIKE '%ID'

UNION ALL

-- Primary keys: PK_ and the table.
SELECT N'primary key', name, N'PK_' + OBJECT_NAME(parent_object_id)
FROM sys.key_constraints
WHERE type = 'PK'
  AND name COLLATE Latin1_General_BIN <> (N'PK_' + OBJECT_NAME(parent_object_id)) COLLATE Latin1_General_BIN

UNION ALL

-- Unique constraints: UQ_, the table and the column.
SELECT N'unique constraint', kc.name, N'UQ_' + OBJECT_NAME(kc.parent_object_id) + N'_' + COL_NAME(ic.object_id, ic.column_id)
FROM sys.key_constraints AS kc
JOIN sys.index_columns AS ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id AND ic.key_ordinal = 1
WHERE kc.type = 'UQ'
  AND kc.name COLLATE Latin1_General_BIN
      <> (N'UQ_' + OBJECT_NAME(kc.parent_object_id) + N'_' + COL_NAME(ic.object_id, ic.column_id)) COLLATE Latin1_General_BIN

UNION ALL

-- Foreign keys: FK_, the table, and the table it points to.
SELECT N'foreign key', name, N'FK_' + OBJECT_NAME(parent_object_id) + N'_' + OBJECT_NAME(referenced_object_id)
FROM sys.foreign_keys
WHERE name COLLATE Latin1_General_BIN
      <> (N'FK_' + OBJECT_NAME(parent_object_id) + N'_' + OBJECT_NAME(referenced_object_id)) COLLATE Latin1_General_BIN

UNION ALL

-- Defaults: DF_, the table and the column.
SELECT N'default', name, N'DF_' + OBJECT_NAME(parent_object_id) + N'_' + COL_NAME(parent_object_id, parent_column_id)
FROM sys.default_constraints
WHERE name COLLATE Latin1_General_BIN
      <> (N'DF_' + OBJECT_NAME(parent_object_id) + N'_' + COL_NAME(parent_object_id, parent_column_id)) COLLATE Latin1_General_BIN

UNION ALL

-- Checks on one column: CK_, the table and the column.
SELECT N'check constraint', name, N'CK_' + OBJECT_NAME(parent_object_id) + N'_' + COL_NAME(parent_object_id, parent_column_id)
FROM sys.check_constraints
WHERE parent_column_id > 0
  AND name COLLATE Latin1_General_BIN
      <> (N'CK_' + OBJECT_NAME(parent_object_id) + N'_' + COL_NAME(parent_object_id, parent_column_id)) COLLATE Latin1_General_BIN

UNION ALL

-- Indexes you made (not the ones behind a key): IX_, the table and the first column.
SELECT N'index', i.name, N'IX_' + OBJECT_NAME(i.object_id) + N'_' + COL_NAME(ic.object_id, ic.column_id)
FROM sys.indexes AS i
JOIN sys.index_columns AS ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.key_ordinal = 1
WHERE OBJECTPROPERTY(i.object_id, 'IsUserTable') = 1
  AND i.is_primary_key = 0 AND i.is_unique_constraint = 0
  AND i.name COLLATE Latin1_General_BIN
      <> (N'IX_' + OBJECT_NAME(i.object_id) + N'_' + COL_NAME(ic.object_id, ic.column_id)) COLLATE Latin1_General_BIN

UNION ALL

-- Procedures: start with a capital, no underscores (so never sp_).
SELECT N'procedure', name, N''
FROM sys.procedures
WHERE name LIKE '%!_%' ESCAPE '!'
   OR LEFT(name, 1) COLLATE Latin1_General_BIN = LOWER(LEFT(name, 1))

UNION ALL

-- Parameters: @, then a capital, no underscores, and Id rather than ID.
SELECT N'parameter', OBJECT_NAME(object_id) + N' ' + name, N''
FROM sys.parameters
WHERE OBJECTPROPERTY(object_id, 'IsProcedure') = 1
  AND (name LIKE '%!_%' ESCAPE '!'
       OR SUBSTRING(name, 2, 1) COLLATE Latin1_General_BIN = LOWER(SUBSTRING(name, 2, 1))
       OR name COLLATE Latin1_General_BIN LIKE '%ID')

ORDER BY Kind, Name;
