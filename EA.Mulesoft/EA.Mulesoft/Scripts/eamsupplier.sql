    DECLARE @sql nvarchar(max);

    DECLARE @keyName nvarchar(100);
    DECLARE @tableName nvarchar(100);
    DECLARE @schemaName nvarchar(100);
    DECLARE foreign_keys CURSOR FORWARD_ONLY FOR
        SELECT ff.[name] AS [key_name]
            ,oo.[name] AS [table_name]
            ,ss.[name] AS [schema_name]
        FROM sys.foreign_keys AS ff with(nolock)
            INNER JOIN sys.objects AS oo with(nolock) ON oo.[object_id] = ff.[parent_object_id]
            INNER JOIN sys.schemas AS ss with(nolock) ON ss.[schema_id] = oo.[schema_id]
        WHERE ss.[name] = N'eamsupplier'
            AND oo.[name] NOT LIKE N'SupplierPayments%';
    OPEN foreign_keys;
    FETCH NEXT FROM foreign_keys INTO @keyName, @tableName, @schemaName
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @sql = N'ALTER TABLE ' + @schemaName + '.' + @tableName + ' DROP CONSTRAINT ' + @keyName + ';';
        EXEC sp_executesql @sql;

        FETCH NEXT FROM foreign_keys INTO @keyName, @tableName, @schemaName;
    END
    CLOSE foreign_keys;
    DEALLOCATE foreign_keys;

    DECLARE @table varchar(100);
    DECLARE schema_tables CURSOR FORWARD_ONLY FOR
        SELECT ss.[name] + '.' + tt.[name] AS [name]
        FROM sys.tables AS tt with(nolock)
            INNER JOIN sys.schemas AS ss with(nolock) ON ss.[schema_id] = tt.[schema_id]
        WHERE ss.[name] = N'eamsupplier'
            AND tt.[name] NOT LIKE N'SupplierPayments%';
    OPEN schema_tables;
    FETCH NEXT FROM schema_tables INTO @table
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @sql = N'DROP TABLE ' + @table;
        EXEC sp_executesql @sql;

        FETCH NEXT FROM schema_tables INTO @table;
    END
    CLOSE schema_tables;
    DEALLOCATE schema_tables;

    SELECT 1
