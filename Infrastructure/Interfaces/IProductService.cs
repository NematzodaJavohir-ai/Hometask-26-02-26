using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IProductService
{
  void CreateProduct(Product product);
    List<Product> GetAllProducts();
    Product? GetProductById(int id);
    void UpdateProduct(Product product);
    void DeleteProduct(int id);
}
