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
    /// Логика взаимодействия для PromoWindow.xaml
    /// </summary>
    public partial class PromoWindow : Window
    {
        private User _currentUser;
        private Promotion _selectedPromotion;
        private List<Promotion> _allPromotions;
        private List<Request> _myRequests;
        private List<Fine> _myFines;

        public PromoWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            txtUserName.Text = user.FullName;
            LoadData();
        }

        private void LoadData()
        {
            _allPromotions = Database.GetActivePromotions();
            _myRequests = Database.GetRequestsByPromoter(_currentUser.Login);
            _myFines = Database.GetFinesByPromoter(_currentUser.Login);

            UpdatePromotionsDisplay();
            UpdateRequestsDisplay();
            UpdateFinesDisplay();
        }

        private void UpdatePromotionsDisplay()
        {
            var filtered = _allPromotions.AsEnumerable();

            // Поиск по названию
            string searchText = txtSearchPromotion.Text.ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(p => p.Name.ToLower().Contains(searchText));
            }

            // Фильтр по локации
            string locationFilter = txtLocationFilter.Text.ToLower();
            if (!string.IsNullOrEmpty(locationFilter))
            {
                filtered = filtered.Where(p => p.Location.ToLower().Contains(locationFilter));
            }

            dgPromotions.ItemsSource = filtered.ToList();
        }

        private void UpdateRequestsDisplay()
        {
            var filtered = _myRequests.AsEnumerable();

            // Поиск
            string searchText = txtSearchRequest.Text.ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(r => r.PromotionName.ToLower().Contains(searchText));
            }

            // Фильтр по статусу
            if (cmbStatusFilter.SelectedItem is ComboBoxItem selected && selected.Content.ToString() != "Все")
            {
                string status = selected.Content.ToString();
                filtered = filtered.Where(r => r.Status == status);
            }

            dgRequests.ItemsSource = filtered.ToList();
        }

        private void UpdateFinesDisplay()
        {
            var filtered = _myFines.AsEnumerable();

            // Поиск
            string searchText = txtSearchFine.Text.ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(f => f.PromotionName.ToLower().Contains(searchText) ||
                                               f.Reason.ToLower().Contains(searchText));
            }

            // Фильтр по оплате
            if (chkShowUnpaid.IsChecked == true)
            {
                filtered = filtered.Where(f => !f.IsPaid);
            }

            dgFines.ItemsSource = filtered.ToList();
        }

        private void BtnSubmitRequest_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPromotion == null)
            {
                MessageBox.Show("Выберите акцию", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка, не подана ли уже заявка
            bool alreadyRequested = _myRequests.Any(r => r.PromotionId == _selectedPromotion.Id &&
                                                          r.Status == "Pending");
            if (alreadyRequested)
            {
                MessageBox.Show("Вы уже подали заявку на эту акцию и ожидаете рассмотрения",
                              "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка, не одобрена ли уже заявка
            bool alreadyApproved = _myRequests.Any(r => r.PromotionId == _selectedPromotion.Id &&
                                                        r.Status == "Approved");
            if (alreadyApproved)
            {
                MessageBox.Show("Вы уже участвуете в этой акции",
                              "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newRequest = new Request
            {
                Id = Database.GetNextRequestId(),
                PromoterLogin = _currentUser.Login,
                PromoterName = _currentUser.FullName,
                PromotionId = _selectedPromotion.Id,
                PromotionName = _selectedPromotion.Name,
                Status = "Pending"
            };

            Database.AddRequest(newRequest);
            _myRequests.Add(newRequest);

            UpdateRequestsDisplay();
            MessageBox.Show("Заявка успешно подана", "Успех",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DgPromotions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedPromotion = dgPromotions.SelectedItem as Promotion;
        }

        private void TxtSearchPromotion_TextChanged(object sender, TextChangedEventArgs e) => UpdatePromotionsDisplay();
        private void TxtLocationFilter_TextChanged(object sender, TextChangedEventArgs e) => UpdatePromotionsDisplay();
        private void TxtSearchRequest_TextChanged(object sender, TextChangedEventArgs e) => UpdateRequestsDisplay();
        private void CmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateRequestsDisplay();
        private void TxtSearchFine_TextChanged(object sender, TextChangedEventArgs e) => UpdateFinesDisplay();
        private void ChkShowUnpaid_Changed(object sender, RoutedEventArgs e) => UpdateFinesDisplay();

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}