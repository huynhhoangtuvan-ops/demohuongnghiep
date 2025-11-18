using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class PasswordReset
    {   
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string Otp { get; set; } = "";
        public DateTime ExpireAt { get; set; }
    }
}
