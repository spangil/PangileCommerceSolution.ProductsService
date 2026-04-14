using Microsoft.EntityFrameworkCore;
using PangileCommerce.DataAccessLayer.Context;
using PangileCommerce.DataAccessLayer.Entities;
using PangileCommerce.DataAccessLayer.RepositoryContracts;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace PangileCommerce.DataAccessLayer.Repositories;

public class ProductsRepository : IProductsRepository
{
    private readonly ApplicationDbContext _dbContext;

    public ProductsRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Product?> AddProduct(Product product)
    {
        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeleteProduct(Guid ProductID)
    {
        Product? existingProduct = await _dbContext.Products.FirstOrDefaultAsync(x=>x.ProductID == ProductID);
        if (existingProduct == null) return false;
        _dbContext.Products.Remove(existingProduct);
        int affectedRowCount = await _dbContext.SaveChangesAsync();
        return affectedRowCount > 0 ;
    }

    public async Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        return await _dbContext.Products.FirstOrDefaultAsync(conditionExpression);
    }

    public async Task<IEnumerable<Product>> GetProducts()
    {
        return await _dbContext.Products.ToListAsync();
    }

    public async Task<IEnumerable<Product?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        return await _dbContext.Products.Where(conditionExpression).ToListAsync();
    }

    public async Task<Product?> UpdateProduct(Product product)
    {
        Product? existingProduct = await _dbContext.Products.FirstOrDefaultAsync(x => x.ProductID == product.ProductID);
        if(existingProduct is null) return null;
        existingProduct.ProductName = product.ProductName;
        existingProduct.Category = product.Category;
        existingProduct.UnitPrice = product.UnitPrice;
        existingProduct.QuantityInStock = product.QuantityInStock;
        return existingProduct;
    }
}
