using System.Collections.Generic;
using System.Security.Principal;
using System.Windows;
using WpfApp1.Models;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private List<Account> _accounts;
        private List<Book> _books;

        public MainWindow()
        {
            InitializeComponent();
            LoadMockData();
        }

        private void LoadMockData()
        {
            _accounts = new List<Account>
            {
                new Client("client", "123", "Иванов И.И.", "№0001"),
                new Employee("emp", "123", "Петрова А.В.", "Менеджер", "Библиотека №1")
            };

            _books = new List<Book>
            {
                new Book { Title = "Преступление и наказание", Author = "Ф. Достоевский", Year = 1866 },
                new Book { Title = "Мастер и Маргарита", Author = "М. Булгаков", Year = 1967 },
                new Book { Title = "Война и мир", Author = "Л. Толстой", Year = 1869 }
            };
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text;
            string password = TxtPassword.Password;

            Account foundAccount = _accounts.Find(a => a.Login == login && a.Password == password);

            if (foundAccount != null)
            {
                AuthPanel.Visibility = Visibility.Collapsed;
                TxtError.Visibility = Visibility.Collapsed;

                if (foundAccount is Client client)
                {
                    TxtClientWelcome.Text = $"Добро пожаловать, {client.FullName} (Карта: {client.CardNumber})";
                    ListBooksClient.ItemsSource = _books;
                    ClientPanel.Visibility = Visibility.Visible;
                }
                else if (foundAccount is Employee emp)
                {
                    TxtEmployeeWelcome.Text = $"Панель сотрудника: {emp.FullName} ({emp.Position} — {emp.Department.Name})";
                    GridBooksEmployee.ItemsSource = _books;
                    EmployeePanel.Visibility = Visibility.Visible;
                }
            }
            else
            {
                TxtError.Text = "Неверный логин или пароль!";
                TxtError.Visibility = Visibility.Visible;
            }
        }
    }
}
