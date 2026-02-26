using System;
using Domain.Entities;
namespace Infrastructure.Interfaces;

public interface IOrderItemService
{
   void CreateOrderItems(OrderItem orderItem);
    List<OrderItem> GetAllOrderItems();
    OrderItem? GetOrderItemById(int id);
    void UpdateOrderItem(OrderItem orderItem);
    void DeleteOrderItem(int id);
}
