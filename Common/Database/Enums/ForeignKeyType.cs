namespace Common.Database.Enums
{
    public enum ForeignKeyType
    {
        None,
        OnDeleteNoAction,
        OnDeleteCascade,
        OnDeleteSetNull,
        OnDeleteSetDefault,
        OnUpdateNoAction,
        OnUpdateCascade,
        OnUpdateSetNull,
        OnUpdateSetDefault
    }
    public static class ForeignKeyTypeFunctions
    {
        public static string GetSqlName(this ForeignKeyType keyType)
        {
            switch (keyType)
            {
                case ForeignKeyType.OnDeleteNoAction:
                    return $"ON DELETE NO ACTION";
                case ForeignKeyType.OnDeleteCascade:
                    return $"ON DELETE CASCADE";
                case ForeignKeyType.OnDeleteSetNull:
                    return $"ON DELETE SET NULL";
                case ForeignKeyType.OnDeleteSetDefault:
                    return $"ON DELETE SET DEFAULT";
                case ForeignKeyType.OnUpdateNoAction:
                    return $"ON UPDATE NO ACTION";
                case ForeignKeyType.OnUpdateCascade:
                    return $"ON UPDATE CASCADE";
                case ForeignKeyType.OnUpdateSetNull:
                    return $"ON UPDATE SET NULL";
                case ForeignKeyType.OnUpdateSetDefault:
                    return $"ON UPDATE SET DEFAULT";
                default:
                    return string.Empty;
            }
        }
    }
}
