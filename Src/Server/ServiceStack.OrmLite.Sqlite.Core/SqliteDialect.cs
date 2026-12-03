using ServiceStack.OrmLite.Sqlite;

namespace ServiceStack.OrmLite;

public static class SqliteDialect
{
    public static IOrmLiteDialectProvider Provider => CMSqliteOrmLiteDialectProvider.Instance;
    public static CMSqliteOrmLiteDialectProvider Instance => CMSqliteOrmLiteDialectProvider.Instance;
    public static SqliteOrmLiteDialectProviderBase Create() => new CMSqliteOrmLiteDialectProvider();
}
