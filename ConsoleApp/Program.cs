using Domain.Entities;
using Infrastructure.Services;

var userservice = new UserService();
var productservice = new ProductService();
var orderservice = new OrderService();

while (true)
{
    Console.WriteLine("\n=== STORE MANAGEMENT SYSTEM ===");
    Console.WriteLine("1. Create User");
    Console.WriteLine("2. Get all users");
    Console.WriteLine("3. Get User by ID");
    Console.WriteLine("4. Delete User");
    Console.WriteLine("5. Update User");
    Console.WriteLine("6. CREATE ORDER");
    Console.WriteLine("0. Exit");

    Console.Write("\nEnter your choice: ");
    if (!int.TryParse(Console.ReadLine(), out int choice)) continue;

    switch (choice)
    {
        case 1: 
        CreateUser(); 
        break;
        case 2: 
        GetAllUsers();
         break;
        case 3:
         GetUserById(); 
         break;
        case 4: 
        DeleteUser(); 
        break;
        case 5: 
        UpdateUser(); 
        break;
        case 6: 
        CreateNewOrder(); 
        break;
        case 0: 
        return;
        default: Console.WriteLine("Neverniy vibor!"); break;
    }
}

//---------------------------------
void CreateUser()
{
    Console.WriteLine("\n=== New User ===");
    var user = new User();
    Console.Write("Fullname: "); user.Fullname = Console.ReadLine();
    Console.Write("Email: "); user.Email = Console.ReadLine();
    Console.Write("Address: "); user.Address = Console.ReadLine();
    Console.Write("Phone: "); user.Phone = Console.ReadLine();
    
    userservice.CreateUser(user);
    Console.WriteLine("User created!");
}

//---------------------------------
void GetAllUsers()
{
    Console.WriteLine("\n=== All Users ===");
    var users = userservice.GetAllUsers();
    foreach (var item in users)
    {
        Console.WriteLine($"ID: {item.Id} | Name: {item.Fullname} | Email: {item.Email}");
    }
}

//---------------------------------
void GetUserById()
{
    Console.Write("\nEnter user ID: ");
    int id = Convert.ToInt32(Console.ReadLine());
    var user = userservice.GetUserById(id);
    if (user == null) { Console.WriteLine("Not found!"); return; }
    Console.WriteLine($"Name: {user.Fullname}, Email: {user.Email}");
}

//---------------------------------
void DeleteUser()
{
    Console.Write("\nEnter ID to delete: ");
    int id = Convert.ToInt32(Console.ReadLine());
    userservice.DeleteUser(id);
}

//---------------------------------
void UpdateUser()
{
    Console.Write("\nEnter ID to update: ");
    int id = Convert.ToInt32(Console.ReadLine());
    var user = userservice.GetUserById(id);
    if (user == null) return;

    Console.Write($"New Name ({user.Fullname}): "); user.Fullname = Console.ReadLine();
    Console.Write($"New Email ({user.Email}): "); user.Email = Console.ReadLine();
    
    userservice.UpdateUser(user);
}

//---------------------------------
void CreateNewOrder()
{
    Console.WriteLine("\n=== Create Order ===");
    Console.Write("Enter User ID: ");
    int uid = Convert.ToInt32(Console.ReadLine());
    Console.Write("Enter Product ID: ");
    int pid = Convert.ToInt32(Console.ReadLine());
    Console.Write("Quantity: ");
    int qty = Convert.ToInt32(Console.ReadLine());
    orderservice.CreateOrder(uid, pid, qty);
}