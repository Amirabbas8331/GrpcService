using Grpc.Core;
using GrpcService1.Models;
using Microsoft.EntityFrameworkCore;

namespace GrpcService1.Services;
public class GetProductService: ProductRepository.ProductRepositoryBase
{
    private readonly ShopDbContext _dbContext;

    public GetProductService(ShopDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public override async Task<GetProductResponseDto> GetProduct(GetProductRequestDto request, ServerCallContext context)
    {
        var product = await _dbContext.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.Id);
        if (product is null)
            throw new Exception("Product Not Found");
        return new GetProductResponseDto() { Id = product.Id, Name = product.Name, Price = product.Price };
    }
    public override async Task<ProductResponseDto> AddProductList(ListOfProduct request, ServerCallContext context)
    {
        var products = request.Products.Select(item => new Models.Product
        {
            Name = item.Name,
            Price = item.Price,
            CategoryId = item.CategoryId 
        }).ToList();
        await _dbContext.Products.AddRangeAsync(products);

        // Commit once
        await _dbContext.SaveChangesAsync();

        return new ProductResponseDto
        {
            Success = true,
            Message = $"{products.Count} products added successfully"
        };
    }
}
