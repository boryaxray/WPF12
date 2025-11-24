using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using wpf12_test.Service;

namespace wpf12_test.Pages
{
    /// <summary>
    /// Логика взаимодействия для UserFormPage.xaml
    /// </summary>
    public partial class UserFormPage : Page, INotifyPropertyChanged
    {
        private UserService _userService;
        public User CurrentUser { get; set; }
        public bool IsEdit { get; set; }

        public ObservableCollection<string> FormErrors { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<string> PasswordErrors { get; set; } = new ObservableCollection<string>();

        public bool CanSave => FormErrors.Count == 0 && PasswordErrors.Count == 0 && IsAllFieldsValid();

        public UserFormPage(UserService userService, User editUser = null)
        {
            InitializeComponent();

            _userService = userService;

            if (editUser != null)
            {
                CurrentUser = new User
                {
                    Id = editUser.Id,
                    Login = editUser.Login,
                    Name = editUser.Name,
                    Email = editUser.Email,
                    Password = editUser.Password,
                    CreatedAt = editUser.CreatedAt
                };
                IsEdit = true;
                PasswordBox.Password = CurrentUser.Password;
            }
            else
            {
                CurrentUser = new User { CreatedAt = DateTime.Now };
            }

            DataContext = this;
            CurrentUser.PropertyChanged += CurrentUser_PropertyChanged;
        }

        private void CurrentUser_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(nameof(CanSave));
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            CurrentUser.Password = PasswordBox.Password;
            UpdatePasswordValidation();
            OnPropertyChanged(nameof(CanSave));
        }

        private void UpdatePasswordValidation()
        {
            PasswordErrors.Clear();

            if (string.IsNullOrWhiteSpace(CurrentUser.Password))
            {
                PasswordErrors.Add("Пароль не может быть пустым");
                return;
            }

            if (CurrentUser.Password.Length < 8)
                PasswordErrors.Add("Пароль должен содержать не менее 8 символов");

            if (!Regex.IsMatch(CurrentUser.Password, "[a-z]") || !Regex.IsMatch(CurrentUser.Password, "[A-Z]"))
                PasswordErrors.Add("Пароль должен содержать как строчные, так и заглавные буквы");

            if (!Regex.IsMatch(CurrentUser.Password, @"\d"))
                PasswordErrors.Add("Пароль должен содержать хотя бы одну цифру");

            if (!Regex.IsMatch(CurrentUser.Password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]"))
                PasswordErrors.Add("Пароль должен содержать хотя бы один специальный символ");
        }
        private bool IsAllFieldsValid()
        {
            return !string.IsNullOrWhiteSpace(CurrentUser.Login) &&
                   !string.IsNullOrWhiteSpace(CurrentUser.Name) &&
                   !string.IsNullOrWhiteSpace(CurrentUser.Email) &&
                   !string.IsNullOrWhiteSpace(CurrentUser.Password) &&
                   PasswordErrors.Count == 0;
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            FormErrors.Clear();
            var result = IsEdit ? _userService.Update(CurrentUser) : _userService.Add(CurrentUser);

            if (result.success)
            {
                NavigationService.GoBack();
            }
            else
            {
                FormErrors.Add(result.error);
            }
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
