using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Models
{
    public class LoginResponse
    {
        public bool success { get; set; }
        public string message { get; set; } = "";
        public UserInfo? user { get; set; }
    }
}
