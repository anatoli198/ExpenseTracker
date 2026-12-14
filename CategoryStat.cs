using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.WPF
{
    public class CategoryStat
    {
        public string Category { get; set; }
        public decimal CurrentTotal { get; set; }
        public decimal PreviousTotal { get; set; }
        public string ChangeText { get; set; }
    }
}
