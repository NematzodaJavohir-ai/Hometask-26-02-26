using System;
using Domain.Entities;
namespace Infrastructure.Interfaces;

public interface IOrderService
{
  void CreateOrder(int userId, int productId, int quantity);
  List<Order> GetAllOrders();

  Order?GetOrderById(int id);

  void UpdateOrder(Order order);

  void DeleteOrder(int id);
}
