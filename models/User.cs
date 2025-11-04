namespace MowlamBackend.Models
{
    // User Model - Represents the users table structure
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "user";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Return user without password (for API responses)
        public object ToSafeObject()
        {
            return new
            {
                Id = this.Id,
                Username = this.Username,
                Role = this.Role,
                CreatedAt = this.CreatedAt,
                UpdatedAt = this.UpdatedAt
            };
        }
    }
}


