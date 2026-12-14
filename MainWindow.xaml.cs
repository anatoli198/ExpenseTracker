using ExpenseTracker.WPF;
using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ExpenseTracker
{
    public partial class MainWindow : Window
    {
        private ExpenseService _service;


        private string[] _categories = new string[]
    {
        "Еда",
        "Транспорт",
        "Жильё",
        "Развлечения",
        "Здоровье",
        "Прочее"
    };
        public MainWindow()
        {
            InitializeComponent();
            ExpenseDatePicker.SelectedDate = DateTime.Today;
            _service = new ExpenseService();
            ExpensesDataGrid.ItemsSource = _service.Expenses;
            CategoryComboBox.ItemsSource = _categories;

            ChartCategoryListBox.ItemsSource = _categories;
            UpdateStatistics();
            ChartCategoryListBox.SelectedIndex = 0;
            UpdateTotal(); 
        }


        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleTextBox.Text;
            string amountText = AmountTextBox.Text;

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Введите название");
                return;
            }

            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию");
                return;
            }

            string category = CategoryComboBox.SelectedItem.ToString();
            DateTime? selectedDate = ExpenseDatePicker.SelectedDate;


            if (!selectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату");
                return;
            }

            DateTime date = selectedDate.Value;


            if (decimal.TryParse(amountText, out decimal amount) && amount > 0)
            {
                _service.Add(title, amount, category, date); 


                TitleTextBox.Text = "";
                AmountTextBox.Text = "";
                CategoryComboBox.SelectedIndex = -1;
                ExpenseDatePicker.SelectedDate = DateTime.Today;

                UpdateTotal(); 
            }
            else
            {
                MessageBox.Show("Введите корректную сумму (число больше нуля)");
            }
        }


        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ExpensesDataGrid.SelectedItem is Expense selected)
            {
                _service.Delete(selected);

                UpdateTotal();
                UpdateStatistics();
                UpdateChart();
            }
            else
            {
                MessageBox.Show("Выберите строку в таблице");
            }
        }

        private void UpdateTotal()
        {
            TotalTextBlock.Text = _service.GetTotal().ToString("N2") + " ₽";
        }



        // СВОДКА ЗА ПЕРИОДЫ 
        private void UpdateStatistics()
        {
            // снимок списка расходов на текущий момент
            var stats = new StatisticsService(_service.Expenses.ToList());
            DateTime today = DateTime.Today;

            // НЕДЕЛЯ (понедельник — воскресенье)
            DateTime curWeekStart = stats.GetWeekStart(today);
            DateTime curWeekEnd = curWeekStart.AddDays(6);
            DateTime prevWeekStart = curWeekStart.AddDays(-7);
            DateTime prevWeekEnd = curWeekStart.AddDays(-1);

            var weekStats = stats.ComparePeriods(curWeekStart, curWeekEnd, prevWeekStart, prevWeekEnd);

            WeekStatsGrid.ItemsSource = weekStats;
            WeekPeriodTextBlock.Text = $"Текущая: {curWeekStart:dd.MM} — {curWeekEnd:dd.MM}";
            WeekPreviousPeriodTextBlock.Text = $"Прошлая: {prevWeekStart:dd.MM} — {prevWeekEnd:dd.MM}";
            WeekTotalTextBlock.Text = weekStats.Sum(s => s.CurrentTotal).ToString("N0") + " ₽";

            // МЕСЯЦ (с 1-го числа до последнего)
            DateTime curMonthStart = new DateTime(today.Year, today.Month, 1);
            DateTime curMonthEnd = curMonthStart.AddMonths(1).AddDays(-1);
            DateTime prevMonthStart = curMonthStart.AddMonths(-1);
            DateTime prevMonthEnd = curMonthStart.AddDays(-1);

            var monthStats = stats.ComparePeriods(curMonthStart, curMonthEnd, prevMonthStart, prevMonthEnd);

            MonthStatsGrid.ItemsSource = monthStats;
            MonthPeriodTextBlock.Text = $"Текущий: {curMonthStart:MMMM yyyy}";
            MonthPreviousPeriodTextBlock.Text = $"Прошлый: {prevMonthStart:MMMM yyyy}";
            MonthTotalTextBlock.Text = monthStats.Sum(s => s.CurrentTotal).ToString("N0") + " ₽";
        }

        // ГРАФИК ПО МЕСЯЦАМ 
        private void UpdateChart()
        {
            // защита: окно ещё не достроено или сервис не создан
            if (MonthlyChart == null || _service == null) return;

            if (ChartCategoryListBox.SelectedItem == null)
            {
                MonthlyChart.ItemsSource = null;
                ChartTitleTextBlock.Text = "Категория не выбрана";
                return;
            }

            string category = ChartCategoryListBox.SelectedItem.ToString();
            var stats = new StatisticsService(_service.Expenses.ToList());

            MonthlyChart.ItemsSource = stats.GetMonthlyTotals(category);
            ChartTitleTextBlock.Text = category;
        }

        // ОБРАБОТЧИКИ 
        private void ChartCategoryListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateChart();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatistics();
            UpdateChart();
        }
    }
}