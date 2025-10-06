using SmartedEdApi.Models;

namespace SmartedEdApi.DTOs
{
    public class UserResponse
    {
        public string Id { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Name { get; set; } = default!;
        public Subscription? Subscription { get; set; }
    }
}