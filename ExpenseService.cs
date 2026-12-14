using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ExpenseTracker
{
    public class ExpenseService
    {
        public ObservableCollection<Expense> Expenses { get; private set; }

        public ExpenseService()
        {
            Expenses = new ObservableCollection<Expense>();

            using (var context = new AppDbContext())
            {
                context.Database.EnsureCreated();

                var savedExpenses = context.Expenses.ToList();
                foreach (var expense in savedExpenses)
                {
                    Expenses.Add(expense);
                }
            }
        }

        public void Add(string title, decimal amount, string category, DateTime date)
        {
            var expense = new Expense
            {
                Title = title,
                Amount = amount,
                Category = category,
                Date = date
            };

            Expenses.Add(expense); 

            using (var context = new AppDbContext())
            {
                context.Expenses.Add(expense); 
                context.SaveChanges(); 
            }
        }

        public void Delete(Expense expense)
        {
            Expenses.Remove(expense);

            using (var context = new AppDbContext())
            {
                context.Expenses.Remove(expense);
                context.SaveChanges();
            }
        }

        public decimal GetTotal()
        {
            return Expenses.Sum(e => e.Amount);
        }
        
    }
}