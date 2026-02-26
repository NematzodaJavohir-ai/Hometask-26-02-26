using System;

namespace Domain.Entities;

public class User
{
 public int Id{get;set;}
 public string Fullname {get;set;}=string.Empty;
 public string Email {get;set;}=string.Empty;
 public string Phone {get;set;}=string.Empty;
 public string Address {get;set;}=string.Empty;

}
