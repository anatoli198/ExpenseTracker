using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.WPF
{
    internal class StatisticsService
    {
        private List<Expense> _expenses;

        public StatisticsService(List<Expense> expenses)
        {
            _expenses = expenses;
        }


        public DateTime GetWeekStart(DateTime date)
        {
            int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.Date.AddDays(-diff);
        }
        // Суммы по категориям за период
        private Dictionary<string, decimal> SumByCategory(DateTime start, DateTime end)
        {
            return _expenses
            .Where(e => e.Date >= start && e.Date <= end)         //фильтр по датам
            .GroupBy(e => e.Category)                             //группируем по категории
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount)); //ключ=категория, значение=сумма
        }
        private string GetChangeText(decimal current, decimal previous)
        {
            if (previous == 0)
            {
                return current == 0 ? "0%" : "нет данных";
            }

            decimal change = (current - previous) / previous * 100;
            string sign = change >= 0 ? "+" : "";
            return sign + Math.Round(change, 1) + "%";
        }




        public List<CategoryStat> ComparePeriods(DateTime curStart, DateTime curEnd, DateTime prevStart, DateTime prevEnd)
        {
            var current = SumByCategory(curStart, curEnd);
            var previous = SumByCategory(prevStart, prevEnd);

            // Берём все категории, что есть хоть в одном периоде
            var allCategories = current.Keys.Union(previous.Keys).ToList();
            var result = new List<CategoryStat>();

            foreach (var category in allCategories)
            {
                decimal cur = current.ContainsKey(category) ? current[category] : 0;
                decimal prev = previous.ContainsKey(category) ? previous[category] : 0;

                result.Add(new CategoryStat
                {
                    Category = category,
                    CurrentTotal = cur,
                    PreviousTotal = prev,
                    ChangeText = GetChangeText(cur, prev)
                });
            }
            return result;
        }

        // Суммы по месяцам для одной категории (последние 6 месяцев)
        public List<MonthlyStat> GetMonthlyTotals(string category)
        {
            var result = new List<MonthlyStat>();
            DateTime today = DateTime.Today;

            for (int i = 5; i >= 0; i--)
            {
                DateTime monthStart = new DateTime(today.Year, today.Month, 1).AddMonths(-i);
                DateTime monthEnd = monthStart.AddMonths(1).AddDays(-1);

                decimal total = _expenses
                    .Where(e => e.Category == category && e.Date >= monthStart && e.Date <= monthEnd)
                    .Sum(e => e.Amount);

                result.Add(new MonthlyStat
                {
                    MonthLabel = monthStart.ToString("MMM"),
                    Total = total
                });
            }

            // Высота столбцов
            decimal max = result.Count > 0 ? result.Max(m => m.Total) : 0;
            foreach (var stat in result)
            {
                stat.BarHeight = max > 0 ? (double)(stat.Total / max) * 200 : 0;
            }

            return result;
        }


    }
}
