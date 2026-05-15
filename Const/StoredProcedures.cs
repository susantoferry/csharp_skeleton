namespace AirTaskerClone_API.Const;

public class StoredProcedures
{
    public class Category
    {
        public const string sp_GetAllCategories = "sp_GetAllCategories";
        public const string sp_GetCategoryById = "sp_GetCategoryById";
        public const string sp_CreateCategory = "sp_CreateCategory";
        public const string sp_UpdateCategory = "sp_UpdateCategory";
        public const string sp_DeleteCategory = "sp_DeleteCategory";
    }
    public class Product
    {
        public const string sp_RestockProduct = "sp_RestockProduct";
    }
}
