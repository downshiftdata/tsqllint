# Disallows use of sys.objects DMV

## Rule Details

More specific DMVs (such as sys.tables) incur less of a performance impact than the generic sys.objects DMV.

Examples of **incorrect** code for this rule:

```tsql
SELECT object_id
FROM sys.objects
WHERE name = 'MyTable'
```

Examples of **correct** code for this rule:

```tsql
SELECT object_id
FROM sys.tables
WHERE name = 'MyTable'
```
