using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.BusinessLogicLayer.ServiceContracts;
using eCommerce.BusinessLogicLayer.Validators;
using FluentValidation;
using FluentValidation.Results;

namespace eCommerce.ProductsMicroService.API.APIEndpoints;

public static class ProductAPIEndpoints
{
   public static IEndpointRouteBuilder MapProductAPIEndpoints(this IEndpointRouteBuilder app)
   {
      //Get /api/products
      app.MapGet("/api/products", async(IProductService productService) =>
      {
         List<ProductResponse> products=await productService.GetProducts();
         return Results.Ok(products);
      });
      
      //Get /api/products/search/product-id/00000-0000-00000-00000
      app.MapGet("/api/products/search/product-id/{ProductID}", async(IProductService productService,Guid ProductID) =>
      {
         //await Task.Delay(100);
         //throw new NotImplementedException();
         ProductResponse? product=await productService.GetProductByCondition(temp=>temp.ProductId==ProductID);
         if (product == null)
         {
            return Results.NotFound();
         }
         return Results.Ok(product);
      });
      
      //Get /api/products/search/xxxxxxxxxxxx
      app.MapGet("/api/products/search/{SearchString}", async(IProductService productService,string SearchString) =>
      {
         List<ProductResponse?> productsByProductName=await productService.GetProductsByCondition(temp=>temp.ProductName!=null && temp.ProductName.Contains(SearchString,StringComparison.OrdinalIgnoreCase));
         List<ProductResponse?> productsByCategory=await productService.GetProductsByCondition(temp=>temp.Category!=null && temp.Category.Contains(SearchString,StringComparison.OrdinalIgnoreCase));
         var products=productsByProductName.Union(productsByCategory);
         return Results.Ok(products);
      });
      
      //Post /api/products/addproduct/product
      app.MapPost("/api/products", async(IProductService productService,IValidator<ProductAddRequest> productAddRequestValidator, ProductAddRequest productAddRequest) =>
      {
         ValidationResult validationResult=  await productAddRequestValidator.ValidateAsync(productAddRequest);
         if (!validationResult.IsValid)
         {
            Dictionary<string,string[]> errors=validationResult.Errors.GroupBy(temp=>temp.PropertyName).ToDictionary(grp=>grp.Key,grp=>grp.Select(err=>err.ErrorMessage).ToArray());
            return Results.ValidationProblem(errors);
         }
         ProductResponse? addedProductResponse=await productService.AddProduct(productAddRequest);
         if (addedProductResponse != null)
         {
            return Results.Created($"/api/products/search/product-id/{addedProductResponse.ProductId}",addedProductResponse);
         }
         else
         {
            return Results.Problem("Could not add product");
         }
      });
      
      //Put /api/products/product
      app.MapPut("/api/products", async(IProductService productService,IValidator<ProductUpdateRequest> productUpdateRequestValidator, ProductUpdateRequest productUpdateRequest) =>
      {
         ValidationResult validationResult=  await productUpdateRequestValidator.ValidateAsync(productUpdateRequest);
         if (!validationResult.IsValid)
         {
            Dictionary<string,string[]> errors=validationResult.Errors.GroupBy(temp=>temp.PropertyName).ToDictionary(grp=>grp.Key,grp=>grp.Select(err=>err.ErrorMessage).ToArray());
            return Results.ValidationProblem(errors);
         }
         ProductResponse? updatedProductResponse=await productService.UpdateProduct(productUpdateRequest);
         if (updatedProductResponse != null)
         {
            return Results.Ok(updatedProductResponse);
         }
         else
         {
            return Results.Problem("Could not update product");
         }
      });
      
      //Delete /api/products/{product-id}
      app.MapDelete("/api/products/{productId}", async(IProductService productService,Guid productId) =>
      {
         bool isDeleted=await productService.DeleteProduct(productId);
         if (isDeleted==true)
         {
            return Results.Ok(isDeleted);
         }
         else
         {
            return Results.Problem("Could not delete product");
         }
      });
      return app;
   } 
}
