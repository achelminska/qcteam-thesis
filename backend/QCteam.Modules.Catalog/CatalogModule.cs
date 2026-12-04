using Microsoft.Extensions.DependencyInjection;
using QCteam.Modules.Catalog.Features.Categories;
using QCteam.Modules.Catalog.Features.Categories.ActivateCategory;
using QCteam.Modules.Catalog.Features.Categories.CreateCategory;
using QCteam.Modules.Catalog.Features.Categories.DeactivateCategory;
using QCteam.Modules.Catalog.Features.Categories.GetCategory;
using QCteam.Modules.Catalog.Features.Categories.ListCategories;
using QCteam.Modules.Catalog.Features.Categories.UpdateCategory;
using QCteam.Modules.Catalog.Features.DefectTypes;
using QCteam.Modules.Catalog.Features.DefectTypes.ActivateDefectType;
using QCteam.Modules.Catalog.Features.DefectTypes.CreateDefectType;
using QCteam.Modules.Catalog.Features.DefectTypes.DeactivateDefectType;
using QCteam.Modules.Catalog.Features.DefectTypes.GetDefectType;
using QCteam.Modules.Catalog.Features.DefectTypes.ListDefectTypes;
using QCteam.Modules.Catalog.Features.DefectTypes.UpdateDefectType;
using QCteam.Modules.Catalog.Features.Dictionaries;
using QCteam.Modules.Catalog.Features.Dictionaries.ActivateDictionary;
using QCteam.Modules.Catalog.Features.Dictionaries.CreateDictionary;
using QCteam.Modules.Catalog.Features.Dictionaries.DeactivateDictionary;
using QCteam.Modules.Catalog.Features.Dictionaries.GetDictionary;
using QCteam.Modules.Catalog.Features.Dictionaries.ListDictionaries;
using QCteam.Modules.Catalog.Features.Dictionaries.UpdateDictionary;
using QCteam.Modules.Catalog.Features.DictionaryItems;
using QCteam.Modules.Catalog.Features.DictionaryItems.ActivateDictionaryItem;
using QCteam.Modules.Catalog.Features.DictionaryItems.CreateDictionaryItem;
using QCteam.Modules.Catalog.Features.DictionaryItems.DeactivateDictionaryItem;
using QCteam.Modules.Catalog.Features.DictionaryItems.ListDictionaryItems;
using QCteam.Modules.Catalog.Features.DictionaryItems.UpdateDictionaryItem;
using QCteam.Modules.Catalog.Features.ProductPhotos;
using QCteam.Modules.Catalog.Features.ProductPhotos.DeleteProductPhoto;
using QCteam.Modules.Catalog.Features.ProductPhotos.DownloadProductPhoto;
using QCteam.Modules.Catalog.Features.ProductPhotos.ListProductPhotos;
using QCteam.Modules.Catalog.Features.ProductPhotos.UploadProductPhoto;
using QCteam.Modules.Catalog.Features.ProductSuppliers;
using QCteam.Modules.Catalog.Features.ProductSuppliers.AddProductSupplier;
using QCteam.Modules.Catalog.Features.ProductSuppliers.ListProductSuppliers;
using QCteam.Modules.Catalog.Features.ProductSuppliers.RemoveProductSupplier;
using QCteam.Modules.Catalog.Features.Products;
using QCteam.Modules.Catalog.Features.Products.ActivateProduct;
using QCteam.Modules.Catalog.Features.Products.CreateProduct;
using QCteam.Modules.Catalog.Features.Products.DeactivateProduct;
using QCteam.Modules.Catalog.Features.Products.GetProduct;
using QCteam.Modules.Catalog.Features.Products.ListProducts;
using QCteam.Modules.Catalog.Features.Products.UpdateProduct;
using QCteam.Modules.Catalog.Features.Specifications;
using QCteam.Modules.Catalog.Features.Specifications.ActivateSpecification;
using QCteam.Modules.Catalog.Features.Specifications.CreateSpecification;
using QCteam.Modules.Catalog.Features.Specifications.DeactivateSpecification;
using QCteam.Modules.Catalog.Features.Specifications.GetSpecification;
using QCteam.Modules.Catalog.Features.Specifications.ListSpecifications;
using QCteam.Modules.Catalog.Features.Specifications.UpdateSpecification;
using QCteam.Modules.Catalog.Features.TemporarySpecifications;
using QCteam.Modules.Catalog.Features.TemporarySpecifications.CreateTemporarySpecification;
using QCteam.Modules.Catalog.Features.TemporarySpecifications.EndTemporarySpecification;
using QCteam.Modules.Catalog.Features.TemporarySpecifications.GetTemporarySpecification;
using QCteam.Modules.Catalog.Features.TemporarySpecifications.ListTemporarySpecifications;
using QCteam.Modules.Catalog.Features.Suppliers;
using QCteam.Modules.Catalog.Features.Suppliers.CreateSupplier;
using QCteam.Modules.Catalog.Features.Suppliers.ActivateSupplier;
using QCteam.Modules.Catalog.Features.Suppliers.DeactivateSupplier;
using QCteam.Modules.Catalog.Features.Suppliers.GetSupplier;
using QCteam.Modules.Catalog.Features.Suppliers.ListSuppliers;
using QCteam.Modules.Catalog.Features.Suppliers.UpdateSupplier;

namespace QCteam.Modules.Catalog;

// Rejestracja wszystkiego, co należy do modułu Catalog. Program.cs woła tylko AddCatalogModule().
public static class CatalogModule
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services)
    {
        // Suppliers
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<CreateSupplierHandler>();
        services.AddScoped<GetSupplierHandler>();
        services.AddScoped<ListSuppliersHandler>();
        services.AddScoped<UpdateSupplierHandler>();
        services.AddScoped<DeactivateSupplierHandler>();
        services.AddScoped<ActivateSupplierHandler>();

        // Categories
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<CreateCategoryHandler>();
        services.AddScoped<GetCategoryHandler>();
        services.AddScoped<ListCategoriesHandler>();
        services.AddScoped<UpdateCategoryHandler>();
        services.AddScoped<DeactivateCategoryHandler>();
        services.AddScoped<ActivateCategoryHandler>();

        // Products
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<CreateProductHandler>();
        services.AddScoped<GetProductHandler>();
        services.AddScoped<ListProductsHandler>();
        services.AddScoped<UpdateProductHandler>();
        services.AddScoped<DeactivateProductHandler>();
        services.AddScoped<ActivateProductHandler>();

        // ProductSuppliers
        services.AddScoped<IProductSupplierService, ProductSupplierService>();
        services.AddScoped<AddProductSupplierHandler>();
        services.AddScoped<ListProductSuppliersHandler>();
        services.AddScoped<RemoveProductSupplierHandler>();

        // ProductPhotos
        services.AddScoped<IProductPhotoService, ProductPhotoService>();
        services.AddScoped<UploadProductPhotoHandler>();
        services.AddScoped<ListProductPhotosHandler>();
        services.AddScoped<DownloadProductPhotoHandler>();
        services.AddScoped<DeleteProductPhotoHandler>();

        // Dictionaries
        services.AddScoped<IDictionaryService, DictionaryService>();
        services.AddScoped<CreateDictionaryHandler>();
        services.AddScoped<GetDictionaryHandler>();
        services.AddScoped<ListDictionariesHandler>();
        services.AddScoped<UpdateDictionaryHandler>();
        services.AddScoped<DeactivateDictionaryHandler>();
        services.AddScoped<ActivateDictionaryHandler>();

        // DictionaryItems
        services.AddScoped<IDictionaryItemService, DictionaryItemService>();
        services.AddScoped<CreateDictionaryItemHandler>();
        services.AddScoped<ListDictionaryItemsHandler>();
        services.AddScoped<UpdateDictionaryItemHandler>();
        services.AddScoped<DeactivateDictionaryItemHandler>();
        services.AddScoped<ActivateDictionaryItemHandler>();

        // DefectTypes
        services.AddScoped<IDefectTypeService, DefectTypeService>();
        services.AddScoped<CreateDefectTypeHandler>();
        services.AddScoped<GetDefectTypeHandler>();
        services.AddScoped<ListDefectTypesHandler>();
        services.AddScoped<UpdateDefectTypeHandler>();
        services.AddScoped<DeactivateDefectTypeHandler>();
        services.AddScoped<ActivateDefectTypeHandler>();

        // Specifications
        services.AddScoped<ISpecificationService, SpecificationService>();
        services.AddScoped<CreateSpecificationHandler>();
        services.AddScoped<GetSpecificationHandler>();
        services.AddScoped<ListSpecificationsHandler>();
        services.AddScoped<UpdateSpecificationHandler>();
        services.AddScoped<DeactivateSpecificationHandler>();
        services.AddScoped<ActivateSpecificationHandler>();

        // TemporarySpecifications
        services.AddScoped<ITemporarySpecificationService, TemporarySpecificationService>();
        services.AddScoped<CreateTemporarySpecificationHandler>();
        services.AddScoped<GetTemporarySpecificationHandler>();
        services.AddScoped<ListTemporarySpecificationsHandler>();
        services.AddScoped<EndTemporarySpecificationHandler>();

        return services;
    }
}
