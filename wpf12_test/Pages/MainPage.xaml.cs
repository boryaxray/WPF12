using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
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
using wpf12_test.Data;
using wpf12_test.Service;

namespace wpf12_test.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private UserService _userService = new UserService();

        public ObservableCollection<User> Users => _userService.Users;

        private User _selectedUser;
        public User SelectedUser
        {
            get => _selectedUser;
            set
            {
                _selectedUser = value;
                OnPropertyChanged(nameof(SelectedUser));
            }
        }

        public MainPage()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void GoToForm(object sender, RoutedEventArgs e)
        {
            var userFormPage = new UserFormPage(_userService);
            NavigationService.Navigate(userFormPage);
        }

        private void DeleteUser(object sender, RoutedEventArgs e)
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Выберите пользователя!");
                return;
            }

            if (MessageBox.Show("Вы действительно хотите удалить пользователя?", "Удалить?",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var result = _userService.Remove(SelectedUser);
                if (!result.success)
                {
                    MessageBox.Show(result.error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditUser(object sender, RoutedEventArgs e)
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Выберите пользователя из списка!");
                return;
            }

            var userFormPage = new UserFormPage(_userService, SelectedUser);
            NavigationService.Navigate(userFormPage);
        }
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}

