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

namespace client
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Phone> phones = new List<Phone>();

        public MainWindow()
        {
            InitializeComponent();

            phones = new List<Phone>
            {
                new Phone { Title = "iPhone 15", Company = "Apple", Price = 99999.99m },
                new Phone { Title = "Galaxy S24", Company = "Samsung", Price = 85000.00m },
                new Phone { Title = "Pixel 8", Company = "Google", Price = 72000.50m },
                new Phone { Title = "Redmi Note 13", Company = "Xiaomi", Price = 24999.99m }
            };

            PhonesListBox.ItemsSource = phones;
        }

        private void AddPhone_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtCompany.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (decimal.TryParse(txtPrice.Text.Replace('.', ','), out decimal price))
            {
                phones.Add(new Phone
                {
                    Title = txtTitle.Text,
                    Company = txtCompany.Text,
                    Price = price
                });

                RefreshListBox();
                ClearInputFields();
            }
            else
            {
                MessageBox.Show("Некорректный формат цены", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RemovePhone_Click(object sender, RoutedEventArgs e)
        {
            var selected = PhonesListBox.SelectedItem as Phone;
            if (selected != null)
            {
                phones.Remove(selected);
                RefreshListBox();
            }
            else
            {
                MessageBox.Show("Выберите телефон для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void PhonesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = PhonesListBox.SelectedItem as Phone;
            if (selected != null)
            {
                txtTitle.Text = selected.Title;
                txtCompany.Text = selected.Company;
                txtPrice.Text = selected.Price.ToString("0.00");
            }
        }

        private void RefreshListBox()
        {
            PhonesListBox.ItemsSource = null;
            PhonesListBox.ItemsSource = phones;
        }

        private void ClearInputFields()
        {
            txtTitle.Clear();
            txtCompany.Clear();
            txtPrice.Clear();
        }
    }
}
