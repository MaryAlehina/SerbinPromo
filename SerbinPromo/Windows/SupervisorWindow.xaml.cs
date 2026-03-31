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

namespace SerbinPromo.Windows
{
    /// <summary>
    /// Логика взаимодействия для SupervisorWindow.xaml
    /// </summary>
    public partial class SupervisorWindow : Window
    {
        private User _currentUser;
        private List<Promotion> _allPromotions;
        private List<Request> _allRequests;
        private List<Fine> _allFines;

        public SupervisorWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            txtUserName.Text = user.FullName;
            LoadData();
        }

        private void LoadData()
        {
            _allPromotions = Database.Promotions.ToList();
            _allRequests = Database.GetAllRequests();
            _allFines = Database.GetAllFines();

            UpdatePromotionsDisplay();
            UpdateRequestsDisplay();
            UpdateFinesDisplay();
        }

        private void UpdatePromotionsDisplay()
        {
            var filtered = _allPromotions.AsEnumerable();

            // Поиск
            string searchText = txtSearchPromotion.Text.ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(p => p.Name.ToLower().Contains(searchText) ||
                                               p.Location.ToLower().Contains(searchText));
            }

            // Фильтр по статусу
            if (cmbStatusFilter.SelectedItem is ComboBoxItem selected && selected.Content.ToString() != "Все")
            {
                string status = selected.Content.ToString();
                filtered = filtered.Where(p => p.Status == status);
            }

            dgPromotions.ItemsSource = filtered.ToList();
        }

        private void UpdateRequestsDisplay()
        {
            var filtered = _allRequests.AsEnumerable();

            // Поиск
            string searchText = txtSearchRequest.Text.ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(r => r.PromoterName.ToLower().Contains(searchText) ||
                                               r.PromotionName.ToLower().Contains(searchText));
            }

            // Фильтр по статусу
            if (cmbRequestStatusFilter.SelectedItem is ComboBoxItem selected && selected.Content.ToString() != "Все")
            {
                string status = selected.Content.ToString();
                filtered = filtered.Where(r => r.Status == status);
            }

            dgRequests.ItemsSource = filtered.ToList();
        }

        private void UpdateFinesDisplay()
        {
            var filtered = _allFines.AsEnumerable();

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

        private void BtnAddPromotion_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddPromotionDialog(_currentUser.Login);
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnAddFine_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddFineDialog(_currentUser.Login);
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnApproveRequest_Click(object sender, RoutedEventArgs e)
        {
            if (dgRequests.SelectedItem is Request selectedRequest)
            {
                selectedRequest.Status = "Approved";
                selectedRequest.ReviewedBy = _currentUser.Login;
                selectedRequest.ReviewDate = DateTime.Now;
                UpdateRequestsDisplay();
                MessageBox.Show("Заявка одобрена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите заявку", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRejectRequest_Click(object sender, RoutedEventArgs e)
        {
            if (dgRequests.SelectedItem is Request selectedRequest)
            {
                selectedRequest.Status = "Rejected";
                selectedRequest.ReviewedBy = _currentUser.Login;
                selectedRequest.ReviewDate = DateTime.Now;
                UpdateRequestsDisplay();
                MessageBox.Show("Заявка отклонена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите заявку", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void TxtSearchPromotion_TextChanged(object sender, TextChangedEventArgs e) => UpdatePromotionsDisplay();
        private void CmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdatePromotionsDisplay();
        private void TxtSearchRequest_TextChanged(object sender, TextChangedEventArgs e) => UpdateRequestsDisplay();
        private void CmbRequestStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateRequestsDisplay();
        private void TxtSearchFine_TextChanged(object sender, TextChangedEventArgs e) => UpdateFinesDisplay();
        private void ChkShowUnpaid_Changed(object sender, RoutedEventArgs e) => UpdateFinesDisplay();
        private void DgRequests_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}