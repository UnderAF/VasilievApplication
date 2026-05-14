using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Models
{
    public class AnimalsResponse
    {
        public bool success { get; set; }
        public List<Animal>? data { get; set; }
        public int count { get; set; }
    }
}
