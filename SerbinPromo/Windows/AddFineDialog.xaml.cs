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
    /// Логика взаимодействия для AddFineDialog.xaml
    /// </summary>
    public partial class AddFineDialog : Window
    {
        private string _issuedBy;

        public AddFineDialog(string issuedBy)
        {
            InitializeComponent();
            _issuedBy = issuedBy;

            // Заполняем промоутеров
            var promoters = Database.Users.Where(u => u.Role == "promoter").ToList();
            cmbPromoter.ItemsSource = promoters;

            // Заполняем акции
            cmbPromotion.ItemsSource = Database.Promotions.Where(p => p.Status == "Active").ToList();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbPromoter.SelectedItem == null || cmbPromotion.SelectedItem == null)
            {
                MessageBox.Show("Выберите промоутера и акцию", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректную сумму штрафа", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtReason.Text))
            {
                MessageBox.Show("Укажите причину штрафа", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var promoter = cmbPromoter.SelectedItem as User;
            var promotion = cmbPromotion.SelectedItem as Promotion;

            var fine = new Fine
            {
                Id = Database.GetNextFineId(),
                PromoterLogin = promoter.Login,
                PromoterName = promoter.FullName,
                PromotionName = promotion.Name,
                Amount = amount,
                Reason = txtReason.Text,
                IssuedBy = _issuedBy,
                IsPaid = false
            };

            Database.AddFine(fine);

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}