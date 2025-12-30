using System.Linq.Expressions;
using eCommerce.DataAccessLayer.Context;
using eCommerce.DataAccessLayer.Entities;
using eCommerce.DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.DataAccessLayer.Repositories;

public class ProductsRepository:IProductsRepository
{
    private readonly ApplicationDbContext _dbContext;
    public ProductsRepository(ApplicationDbContext  dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<IEnumerable<Product>> GetProducts()
    {
        return await _dbContext.Products.ToListAsync();
    }

    public async Task<IEnumerable<Product?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        return await _dbContext.Products.Where(conditionExpression).ToListAsync();
    }

    public async Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        return await _dbContext.Products.FirstOrDefaultAsync(conditionExpression);
    }

    public async Task<Product?> AddProduct(Product product)
    {
        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync();
        return product;
    }

    public async Task<Product?> UpdateProduct(Product product)
    {
        Product? existingProduct=await _dbContext.Products.FirstOrDefaultAsync(productItem=>productItem.ProductId==product.ProductId);
        if (existingProduct != null)
        {
            existingProduct.ProductName = product.ProductName;
            existingProduct.UnitPrice = product.UnitPrice;
            existingProduct.QuantityInStock = product.QuantityInStock;
            existingProduct.Category = product.Category;
            await _dbContext.SaveChangesAsync();
            return product;
        }

        return null;
    }

    public async Task<bool> DeleteProduct(Guid productID)
    {
        Product? existingProduct=await _dbContext.Products.FirstOrDefaultAsync(product => product.ProductId == productID);
        if (existingProduct != null)
        {
            _dbContext.Products.Remove(existingProduct);
            int noOfRowsEffected=await _dbContext.SaveChangesAsync();
            return noOfRowsEffected>0;
        }
        return false;
    }
}