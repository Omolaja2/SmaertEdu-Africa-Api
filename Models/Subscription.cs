using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartedEdApi.Models
{
    public class Subscription
    {
        public int Id { get; set; }
        public string Plan { get; set; } = "free";   // free, premium, pro
        public string Status { get; set; } = "active"; // active, expired, none
        public string? CourseId { get; set; }
        public DateTime? ExpiresAt { get; set; }

        public string UserId { get; set; } = default!;
        public User? User { get; set; }
    }
}