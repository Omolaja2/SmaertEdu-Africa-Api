using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartedEdApi.Models
{
    public class User
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Email { get; set; }  = default!;
        public string Name { get; set; }  = default!;
        public string PasswordHash { get; set; }  = default!;

        public Subscription Subscription { get; set; } = default!;
    }
}