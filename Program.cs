namespace ExpenseTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Expense> expenses = new List<Expense>();

            AddExpense(expenses, "Хлеб", 80, "Еда");
            AddExpense(expenses, "Метро", 100, "Транспорт");
            AddExpense(expenses, "Автобус", 90, "Транспорт");
            PrintAllExpenses(expenses);
            Console.WriteLine($"Всего расходов: {expenses.Count}");
        }
        static void AddExpense(List<Expense> expenses, string title, decimal amount, string category)
        {
            Expense expense = new Expense { Title = title, Amount = amount, Category = category, Date = DateTime.Today };
            expenses.Add(expense);
        }
        static void PrintAllExpenses(List<Expense> expenses)
        {
            foreach (Expense expense in expenses)
            {
                
                Console.WriteLine($"{expense.Title} - {expense.Amount} ({expense.Category})");
            }
        }

    }

}
