using SerbinPromo.Windows;
using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace SerbinPromo
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        private User _currentUser;
        private Fine _selectedFine;

        public AdminWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            txtUserName.Text = user.FullName;
            LoadData();
        }

        private void LoadData()
        {
            UpdateUsersDisplay();
            UpdateFinesDisplay();
            UpdateStatistics();
        }

        private void UpdateUsersDisplay()
        {
            var filtered = Database.Users.AsEnumerable();

            // Поиск
            string searchText = txtSearchUser.Text.ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(u => u.FullName.ToLower().Contains(searchText) ||
                                               u.Login.ToLower().Contains(searchText));
            }

            // Фильтр по роли
            if (cmbRoleFilter.SelectedItem is ComboBoxItem selected && selected.Content.ToString() != "Все")
            {
                string role = selected.Content.ToString();
                filtered = filtered.Where(u => u.Role == role);
            }

            dgUsers.ItemsSource = filtered.ToList();
        }

        private void UpdateFinesDisplay()
        {
            var filtered = Database.GetAllFines().AsEnumerable();

            // Поиск
            string searchText = txtSearchFine.Text.ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(f => f.PromoterName.ToLower().Contains(searchText));
            }

            // Фильтр по оплате
            if (chkShowUnpaid.IsChecked == true)
            {
                filtered = filtered.Where(f => !f.IsPaid);
            }

            dgFines.ItemsSource = filtered.ToList();
        }

        private void UpdateStatistics()
        {
            var users = Database.Users;
            var promotions = Database.Promotions;
            var fines = Database.GetAllFines();

            txtTotalUsers.Text = $"Всего пользователей: {users.Count}";
            txtTotalPromoters.Text = $"Промоутеров: {users.Count(u => u.Role == "promoter")}";
            txtTotalPromotions.Text = $"Всего акций: {promotions.Count}";
            txtTotalFines.Text = $"Всего штрафов: {fines.Count}";
            txtTotalFinesAmount.Text = $"Общая сумма штрафов: {fines.Sum(f => f.Amount):C}";
            txtUnpaidFines.Text = $"Неоплаченных штрафов: {fines.Count(f => !f.IsPaid)} на сумму {fines.Where(f => !f.IsPaid).Sum(f => f.Amount):C}";
        }

        private void BtnAddFine_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddFineDialog(_currentUser.Login);
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnMarkPaid_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedFine != null)
            {
                if (!_selectedFine.IsPaid)
                {
                    _selectedFine.IsPaid = true;
                    _selectedFine.PaidDate = DateTime.Now;
                    UpdateFinesDisplay();
                    UpdateStatistics();
                    MessageBox.Show("Штраф отмечен как оплаченный", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Штраф уже оплачен", "Внимание",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Выберите штраф", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DgFines_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedFine = dgFines.SelectedItem as Fine;
        }

        private void TxtSearchUser_TextChanged(object sender, TextChangedEventArgs e) => UpdateUsersDisplay();
        private void CmbRoleFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateUsersDisplay();
        private void TxtSearchFine_TextChanged(object sender, TextChangedEventArgs e) => UpdateFinesDisplay();
        private void ChkShowUnpaid_Changed(object sender, RoutedEventArgs e) => UpdateFinesDisplay();
        private void BtnRefreshStats_Click(object sender, RoutedEventArgs e) => UpdateStatistics();

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}