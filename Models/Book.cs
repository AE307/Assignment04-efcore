using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment04_efcore.Models
{
    internal class Book: Product
    {
        public string Author { get; set; }
    }
}
