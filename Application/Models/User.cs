using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Models
{
    public class User
    {
        public int id { get; set; }
        public string username { get; set; } = "";
        public string full_name { get; set; } = "";
        public string phone { get; set; } = "";
        public string role { get; set; } = "";
        public string created_at { get; set; } = "";
    }
}
