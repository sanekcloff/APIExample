using System.Net.Http.Json;

internal class Program
{
    private static readonly HttpClient client = new HttpClient();
    private static readonly string baseUrl = "https://localhost:7176/api/users";

    static async Task Main(string[] args)
    {
        Console.WriteLine("User Management Console Application");
        Console.WriteLine("====================================");

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\nChoose an option:");
            Console.WriteLine("1. List all users");
            Console.WriteLine("2. Get user by ID");
            Console.WriteLine("3. Create new user");
            Console.WriteLine("4. Update user");
            Console.WriteLine("5. Delete user");
            Console.WriteLine("6. Exit");
            Console.Write("> ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await ListUsers();
                    break;
                case "2":
                    await GetUserById();
                    break;
                case "3":
                    await CreateUser();
                    break;
                case "4":
                    await UpdateUser();
                    break;
                case "5":
                    await DeleteUser();
                    break;
                case "6":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }

    static async Task ListUsers()
    {
        try
        {
            var users = await client.GetFromJsonAsync<User[]>(baseUrl);
            Console.WriteLine("\nUsers:");
            foreach (var user in users)
            {
                Console.WriteLine($"ID: {user.Id}, Login: {user.Login}, Nickname: {user.Nickname}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static async Task GetUserById()
    {
        Console.Write("Enter user ID: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            try
            {
                var user = await client.GetFromJsonAsync<User>($"{baseUrl}/{id}");
                if (user != null)
                {
                    Console.WriteLine($"\nUser found:");
                    Console.WriteLine($"ID: {user.Id}");
                    Console.WriteLine($"Login: {user.Login}");
                    Console.WriteLine($"Nickname: {user.Nickname}");
                    Console.WriteLine($"Password: {user.Password}");
                }
                else
                {
                    Console.WriteLine("User not found!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Invalid ID!");
        }
    }

    static async Task CreateUser()
    {
        Console.Write("Enter login: ");
        var login = Console.ReadLine();
        Console.Write("Enter password: ");
        var password = Console.ReadLine();
        Console.Write("Enter nickname: ");
        var nickname = Console.ReadLine();

        var newUser = new User
        {
            Login = login,
            Password = password,
            Nickname = nickname
        };

        try
        {
            var response = await client.PostAsJsonAsync(baseUrl, newUser);
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("User created successfully!");
            }
            else
            {
                Console.WriteLine($"Error: {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static async Task UpdateUser()
    {
        Console.Write("Enter user ID to update: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            Console.Write("Enter new login: ");
            var login = Console.ReadLine();
            Console.Write("Enter new password: ");
            var password = Console.ReadLine();
            Console.Write("Enter new nickname: ");
            var nickname = Console.ReadLine();

            var updatedUser = new User
            {
                Id = id,
                Login = login,
                Password = password,
                Nickname = nickname
            };

            try
            {
                var response = await client.PutAsJsonAsync($"{baseUrl}/{id}", updatedUser);
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("User updated successfully!");
                }
                else
                {
                    Console.WriteLine($"Error: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Invalid ID!");
        }
    }

    static async Task DeleteUser()
    {
        Console.Write("Enter user ID to delete: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            try
            {
                var response = await client.DeleteAsync($"{baseUrl}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("User deleted successfully!");
                }
                else
                {
                    Console.WriteLine($"Error: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Invalid ID!");
        }
    }
}

// Модель пользователя для консольного приложения
public class User
{
    public int Id { get; set; }
    public string Nickname { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }
}