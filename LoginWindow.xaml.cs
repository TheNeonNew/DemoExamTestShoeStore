using Microsoft.Data.SqlClient;
using System.Data;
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
using DemoExamTestShoeStore.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace DemoExamTestShoeStore
{
    public partial class LoginWindow : Window
    {
        private readonly ApplicationContext _context;

        public LoginWindow()
        {
            InitializeComponent();
            _context = new ApplicationContext(); // Создаем контекст, он у тебя сконфигурирован
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Поиск пользователя с таким логином и паролем
            var user = await _context.Users
                .Include(u => u.IdRoleNavigation)  // Подгружаем роль пользователя
                .FirstOrDefaultAsync(u => u.LoginUser == login && u.PasswordUser == password);

            if (user != null)
            {
                MessageBox.Show($"Добро пожаловать, {user.Fiouser}! Ваша роль: {user.IdRoleNavigation.RoleName}", "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);

                // Здесь можно открыть главное окно приложения и передать пользователя
                // Например:
                var mainWindow = new ListProducts(user);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        protected override void OnClosed(System.EventArgs e)
        {
            base.OnClosed(e);
            _context.Dispose(); // Освобождаем контекст при закрытии окна
        }
    }
}