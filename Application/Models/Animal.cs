using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Models
{
    public class Animal
    {
        public int id { get; set; }
        public string name { get; set; } = "";
        public string species { get; set; } = "";
        public int age { get; set; }
        public string status { get; set; } = "";
    }
}