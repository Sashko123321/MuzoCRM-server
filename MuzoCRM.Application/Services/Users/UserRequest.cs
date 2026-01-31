    using MuzoCRM.Domain.Models;

    namespace MuzoCRM.Application.Services.Users;

    public class UserRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Password { get; set; } 
        public string? PhoneNumber { get; set; }
        public RoleType Role { get; set; }
        public bool IsActive { get; set; }
    }