using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingDesktop
{
    public class LoginResult
    {
        public bool success { get; set; }
        public int userId { get; set; }
        public string fullName { get; set; } = "";
        public string role { get; set; } = "";
    }
}
