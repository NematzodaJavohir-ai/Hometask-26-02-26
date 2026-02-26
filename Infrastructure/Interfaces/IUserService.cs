using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IUserService
{
void CreateUser(User user);
  List<User> GetAllUsers();

  User?GetUserById(int id);

  void UpdateUser(User user);

  int DeleteUser(int id);
}
