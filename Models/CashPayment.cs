using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment04_efcore.Models
{
    internal class CashPayment: Payment
    {
        public string Currency { get; set; }
    }
}
