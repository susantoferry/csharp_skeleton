public static class Routes
{
  public static class Category
  {
    public const string GetAll = "api/category";
    public const string GetById = "api/category/{id:int}";
    public const string Create = "api/category";
    public const string Update = "api/category/{id:int}";
    public const string Delete = "api/category/{id:int}";
  }

  public static class Product
  {
    public const string GetAll = "api/products";
    public const string GetById = "api/products/{id:int}";
    public const string Search = "api/products/search";
    public const string ByCategory = "api/products/by-category";
    public const string LowStock = "api/products/low-stock";
    public const string SalesReport = "api/products/sales-report";
    public const string Create = "api/products";
    public const string Update = "api/products/{id:int}";
    public const string Delete = "api/products/{id:int}";
    public const string Restock = "api/products/{id:int}/restock";
  }
}