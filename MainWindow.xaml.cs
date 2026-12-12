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

            UpdateTotal(); 
        }


        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleTextBox.Text;
            string amountText = AmountTextBox.Text;

            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию");
                return;
            }

            string category = CategoryComboBox.SelectedItem.ToString();
            DateTime? selectedDate = ExpenseDatePicker.SelectedDate;

            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию");
                return;
            }


            if (!selectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату");
                return;
            }

            DateTime date = selectedDate.Value;


            if (decimal.TryParse(amountText, out decimal amount))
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
                MessageBox.Show("Введите корректную сумму");
            }
        }


        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {

            if (ExpensesDataGrid.SelectedItem is Expense selected)
            {
                _service.Delete(selected); 
                UpdateTotal(); 
            }
        }

        private void UpdateTotal()
        {
            TotalTextBlock.Text = _service.GetTotal().ToString() + " руб.";
        }
    }
}