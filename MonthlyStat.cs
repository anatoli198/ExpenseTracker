using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.WPF
{
    public class MonthlyStat
    {
        public string MonthLabel { get; set; }
        public decimal Total {  get; set; }
        public double BarHeight { get; set; }
    }
}
