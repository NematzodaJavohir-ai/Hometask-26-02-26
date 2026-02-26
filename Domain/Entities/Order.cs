using System;

namespace Domain.Entities;

public class Order
{
   public int Id {get;set;}
   public int  UserId {get;set;}
   public decimal TotalAmount{get;set;}
   public string Status {get;set;}=string.Empty;
   public DateTime CreatedAt{get;set;}
   public DateTime? DeliveredAt {get;set;}

}
