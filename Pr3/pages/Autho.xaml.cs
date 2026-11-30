using kataev_rul.Services;
using kataev_rul.Properties;
using Pr3.Models;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Threading;
using kataev_rul;

namespace kataev_rul.Pages
{
    public partial class Autho : Page
    {
        //ПЕРЕМЕННЫЕ ДЛЯ ЗАЩИТЫ ОТ ПОДБОРА
        private int attemptsLeft = 3;
        private DispatcherTimer lockoutTimer; // Таймер для обратного отсчета блокировки
        private int secondsLeft = 0;

        public Autho()
        {
            InitializeComponent();

            //ИНИЦИАЛИЗАЦИЯ ТАЙМЕРА 
            lockoutTimer = new DispatcherTimer();
            lockoutTimer.Interval = TimeSpan.FromSeconds(1);
            lockoutTimer.Tick += LockoutTimer_Tick;
            CheckPersistentLockout();
        }

        // МЕТОД ДЛЯ ЗАЩИТЫ ОТ ПЕРЕЗАПУСКА 
        private void CheckPersistentLockout()
        {
            // Берем время окончания блокировки, сохраненное в настройках
            DateTime lockoutEndTime = Properties.Settings.Default.LockoutEndTime;

            if (lockoutEndTime > DateTime.Now)
            {
                // Вычисляем сколько секунд осталось
                TimeSpan remaining = lockoutEndTime - DateTime.Now;
                secondsLeft = (int)Math.Ceiling(remaining.TotalSeconds);
                StartLockout(secondsLeft);
            }
        }

        private void btnEnterGuest_Click(object sender, RoutedEventArgs e)
        {
            // ПРОВЕРКА ВРЕМЕНИ ДЛЯ ГОСТЯ 
            TimeSpan now = DateTime.Now.TimeOfDay;
            if (now < new TimeSpan(10, 0, 0) || now >= new TimeSpan(19, 0, 0))
            {
                MessageBox.Show("Доступ запрещен. Рабочее время системы: с 10:00 до 19:00",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                
                LogLoginAttempt("Гость", false, "Попытка входа в нерабочее время");
                return;
            }
            

            NavigationService.Navigate(new Client(null, null));
        }

        private void GenerateCaptcha()
        {
            // Показ элементы капчи
            tblCaptcha.Visibility = Visibility.Visible;
            tbCaptcha.Visibility = Visibility.Visible;
            btnRefreshCaptcha.Visibility = Visibility.Visible;

            // Генерируем случайный текст капчи
            string captchaText = CaptchaGenerator.GenerateCaptchaText(6);
            tblCaptcha.Text = captchaText;
            tblCaptcha.TextDecorations = TextDecorations.Strikethrough; // Зачеркиваем текст
            tbCaptcha.Text = string.Empty; // Очищаем поле ввода
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {

            if (secondsLeft > 0) return;

            // ПРОВЕРКА ВРЕМЕНИ ДЛЯ АВТОРИЗАЦИИ 
            TimeSpan now = DateTime.Now.TimeOfDay;
            if (now < new TimeSpan(10, 0, 0) || now >= new TimeSpan(19, 0, 0))
            {
                MessageBox.Show("Доступ запрещен. Рабочее время системы: с 10:00 до 19:00",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                
                LogLoginAttempt(tbLogin.Text.Trim(), false, "Попытка входа в нерабочее время");
                return;
            }
 
            


            string login = tbLogin.Text.Trim();
            string password = chkShowPassword.IsChecked == true ? tbPasswordVisible.Text.Trim() : pbPassword.Password.Trim();
            // Ищем пользователя в базе данных
            var user = UserRepository.Find(login, password);
            //  Записываем попытку входа в таблицу LoginHistory
            LogLoginAttempt(login, user != null, user == null ? "Неверный логин или пароль" : "Успешно");

            if (user != null)
            {
                MessageBox.Show("Вы вошли как: " + user.FirstName + " " + user.LastName);
                NavigationService.Navigate(new Client(user, "Пользователь"));
                return;
            }


            attemptsLeft--;
            tblAttempts.Text = "Осталось попыток: " + attemptsLeft;
            tblAttempts.Visibility = Visibility.Visible;

            if (attemptsLeft == 2)
            {
                GenerateCaptcha();
                MessageBox.Show("Неверный логин или пароль! Осталось попыток: 2");
            }
            else if (attemptsLeft == 1)
            {
                GenerateCaptcha();
                MessageBox.Show("Неверный логин или пароль! Осталось попыток: 1");
            }
            else if (attemptsLeft <= 0)
            {

                StartLockout(20);

                // Сохраняем время окончания блокировки в настройках 
                Properties.Settings.Default.LockoutEndTime = DateTime.Now.AddSeconds(20);
            }
        }

        //МЕТОД ЗАПУСКА БЛОКИРОВКИ ИНТЕРФЕЙСА
        private void StartLockout(int seconds)
        {
            secondsLeft = seconds;
            tblLockout.Visibility = Visibility.Visible;
            tblLockout.Text = $"Превышено число попыток. Повторный ввод доступен через: {secondsLeft} сек.";

            tbLogin.IsEnabled = false;
            pbPassword.IsEnabled = false;
            tbPasswordVisible.IsEnabled = false;
            tbCaptcha.IsEnabled = false;
            chkShowPassword.IsEnabled = false;
            btnEnter.IsEnabled = false;
            btnRefreshCaptcha.IsEnabled = false;

            lockoutTimer.Start();
        }

        //МЕТОД ОБРАТНОГО ОТСЧЕТА И РАЗБЛОКИРОВКИ 
        private void LockoutTimer_Tick(object sender, EventArgs e)
        {
            secondsLeft--;
            if (secondsLeft > 0)
            {

                tblLockout.Text = $"Превышено число попыток. Повторный ввод доступен через: {secondsLeft} сек.";
            }
            else
            {

                lockoutTimer.Stop();
                tblLockout.Visibility = Visibility.Collapsed;
                attemptsLeft = 3;
                tblAttempts.Visibility = Visibility.Collapsed;


                tbLogin.IsEnabled = true;
                pbPassword.IsEnabled = true;
                tbPasswordVisible.IsEnabled = true;
                tbCaptcha.IsEnabled = true;
                chkShowPassword.IsEnabled = true;
                btnEnter.IsEnabled = true;
                btnRefreshCaptcha.IsEnabled = true;

                // Скрываем капчу
                tblCaptcha.Visibility = Visibility.Collapsed;
                tbCaptcha.Visibility = Visibility.Collapsed;
                btnRefreshCaptcha.Visibility = Visibility.Collapsed;

                // Сбрасываем сохраненное время блокировки
                kataev_rul.Properties.Settings.Default.LockoutEndTime = DateTime.MinValue;
            }
        }

        private void btnRefreshCaptcha_Click(object sender, RoutedEventArgs e) => GenerateCaptcha();
        private void chkShowPassword_Checked(object sender, RoutedEventArgs e)
        {
            // Копируем пароль в видимое поле и показываем его
            tbPasswordVisible.Text = pbPassword.Password;
            tbPasswordVisible.Visibility = Visibility.Visible;
            pbPassword.Visibility = Visibility.Collapsed;
        }

        private void chkShowPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            // Возвращаем скрытое поле обратно
            pbPassword.Password = tbPasswordVisible.Text;
            pbPassword.Visibility = Visibility.Visible;
            tbPasswordVisible.Visibility = Visibility.Collapsed;
        }

        //ЗАПИСЬ В БД
        private void LogLoginAttempt(string login, bool isSuccess, string failReason)
        {
            try
            {

                using (var db = new Студия_ЗвукозаписиEntities())
                {

                    var history = new LoginHistory
                    {
                        UserLogin = login,
                        AttemptTime = DateTime.Now,
                        IsSuccess = isSuccess,
                        FailReason = failReason
                    };
                    db.LoginHistory.Add(history);
                    db.SaveChanges();
                }
            }
            catch { }
        }
    }
}