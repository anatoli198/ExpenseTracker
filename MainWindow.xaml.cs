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
        public MainWindow()
        {
            InitializeComponent(); 

            _service = new ExpenseService();
            ExpensesDataGrid.ItemsSource = _service.Expenses; 
            UpdateTotal(); 
        }


        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleTextBox.Text;
            string amountText = AmountTextBox.Text;
            string category = CategoryTextBox.Text;

            if (decimal.TryParse(amountText, out decimal amount))
            {
                _service.Add(title, amount, category); 


                TitleTextBox.Text = "";
                AmountTextBox.Text = "";
                CategoryTextBox.Text = "";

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