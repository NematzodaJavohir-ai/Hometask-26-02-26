using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ICategoryService
{
  void CreateCategory(Category category);
    List<Category> GetAllCategories();
    Category? GetCategoryById(int id);
    void UpdateCategory(Category category);
    void DeleteCategory(int id);
}
