using Pr3.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Threading;

namespace kataev_rul.Pages
{
    public partial class Client : Page
    {
        private Pr3.Models.user _currentUser;
        private string _currentRole;
        private DispatcherTimer _sessionTimer;

        public Client(Pr3.Models.user user, string role)
        {
            InitializeComponent();

            _currentUser = user;
            _currentRole = role;

            // Инициализация таймера смены
            _sessionTimer = new DispatcherTimer();
            _sessionTimer.Interval = TimeSpan.FromSeconds(1);
            _sessionTimer.Tick += SessionTimer_Tick;
            _sessionTimer.Start();

            // Сразу обновляем интерфейс при входе
            UpdateInterface();
        }

        // Таймер срабатывает каждую секунду
        private void SessionTimer_Tick(object sender, EventArgs e)
        {
            UpdateInterface();
        }

        private void UpdateInterface()
        {
            TimeSpan now = DateTime.Now.TimeOfDay;

            
            string greeting = "";
            if (now >= new TimeSpan(10, 0, 0) && now <= new TimeSpan(12, 0, 59))
                greeting = "Доброе утро";
            else if (now >= new TimeSpan(12, 1, 0) && now <= new TimeSpan(17, 0, 59))
                greeting = "Добрый день";
            else if (now >= new TimeSpan(17, 1, 0) && now <= new TimeSpan(19, 0, 0))
                greeting = "Добрый вечер";

           
            string fio = "Гость";
            if (_currentUser != null)
            {
                fio = string.Join(" ", new[] { _currentUser.LastName, _currentUser.FirstName, _currentUser.Patronymic }
                        .Where(s => !string.IsNullOrWhiteSpace(s)));
            }

            
            GreetingTextBlock.Text = $"{greeting}, {fio}!";
            RoleTextBlock.Text = $"Роль: {_currentRole}";

            
            TimeSpan endTime = new TimeSpan(19, 0, 0);

            if (now < endTime)
            {
                TimeSpan timeLeft = endTime - now;
                TimerTextBlock.Text = $"До конца смены: {timeLeft.Hours:D2}:{timeLeft.Minutes:D2}:{timeLeft.Seconds:D2}";
            }
            else if (now >= new TimeSpan(19, 0, 1))
            {
                _sessionTimer.Stop();
                MessageBox.Show("Рабочий день окончен. Сеанс завершен.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new Autho());
            }
        }

        // Кнопка "Выйти"
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (_sessionTimer != null)
                _sessionTimer.Stop();

            NavigationService.Navigate(new Autho());
        }

        // Остановка таймера при уходе со страницы 
        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            if (_sessionTimer != null)
                _sessionTimer.Stop();
        }
    }
}