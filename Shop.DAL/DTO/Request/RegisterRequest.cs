using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.DAL.DTO.Request
{
    public class RegisterRequest
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string Password { get; set; }
        
    }
}
