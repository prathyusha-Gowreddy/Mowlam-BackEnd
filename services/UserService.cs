using System.Text.Json;
using MowlamBackend.Models;

namespace MowlamBackend.Services
{
    // User Service - Business logic layer
    public class UserService
    {
        private readonly string _dataFilePath;
        private List<User> _users;

        public UserService()
        {
            _dataFilePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "users.json");
            _users = LoadUsers();
        }

        // Load users from JSON file
        private List<User> LoadUsers()
        {
            try
            {
                if (!File.Exists(_dataFilePath))
                {
                    return new List<User>();
                }

                var json = File.ReadAllText(_dataFilePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                return JsonSerializer.Deserialize<List<User>>(json, options) ?? new List<User>();
            }
            catch
            {
                return new List<User>();
            }
        }

        // Save users to JSON file
        private void SaveUsers()
        {
            try
            {
                var directory = Path.GetDirectoryName(_dataFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                var json = JsonSerializer.Serialize(_users, options);
                File.WriteAllText(_dataFilePath, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving users: {ex.Message}");
            }
        }

        // Get all users
        public List<User> GetAllUsers()
        {
            _users = LoadUsers();
            return _users;
        }

        // Get user by ID
        public User? GetUserById(int id)
        {
            _users = LoadUsers();
            return _users.FirstOrDefault(u => u.Id == id);
        }

        // Get user by username
        public User? GetUserByUsername(string username)
        {
            _users = LoadUsers();
            return _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        // Create new user
        public User CreateUser(string username, string password, string role = "user")
        {
            _users = LoadUsers();

            // Check if username already exists
            if (_users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Username already exists");
            }

            // Generate new ID
            var newId = _users.Count > 0 ? _users.Max(u => u.Id) + 1 : 1;

            var newUser = new User
            {
                Id = newId,
                Username = username,
                Password = password,
                Role = role,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _users.Add(newUser);
            SaveUsers();

            return newUser;
        }

        // Update user
        public User UpdateUser(int id, User updatedUser)
        {
            _users = LoadUsers();
            var userIndex = _users.FindIndex(u => u.Id == id);

            if (userIndex == -1)
            {
                throw new Exception("User not found");
            }

            // Check if username is being updated and already exists
            if (!string.IsNullOrEmpty(updatedUser.Username) && 
                _users.Any(u => u.Username.Equals(updatedUser.Username, StringComparison.OrdinalIgnoreCase) && u.Id != id))
            {
                throw new Exception("Username already exists");
            }

            // Update user
            _users[userIndex].Username = updatedUser.Username ?? _users[userIndex].Username;
            _users[userIndex].Password = updatedUser.Password ?? _users[userIndex].Password;
            _users[userIndex].Role = updatedUser.Role ?? _users[userIndex].Role;
            _users[userIndex].UpdatedAt = DateTime.UtcNow;

            SaveUsers();

            return _users[userIndex];
        }

        // Delete user
        public User DeleteUser(int id)
        {
            _users = LoadUsers();
            var user = _users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                throw new Exception("User not found");
            }

            _users.Remove(user);
            SaveUsers();

            return user;
        }

        // Authenticate user (login)
        public User? AuthenticateUser(string username, string password)
        {
            _users = LoadUsers();
            var user = _users.FirstOrDefault(u => 
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && 
                u.Password == password);

            return user;
        }

        // Get users by role
        public List<User> GetUsersByRole(string role)
        {
            _users = LoadUsers();
            return _users.Where(u => u.Role.Equals(role, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}


