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
    /// Логика взаимодействия для AddPromotionDialog.xaml
    /// </summary>
    public partial class AddPromotionDialog : Window
    {
        private string _supervisorLogin;

        public AddPromotionDialog(string supervisorLogin)
        {
            InitializeComponent();
            _supervisorLogin = supervisorLogin;
            dpStartDate.SelectedDate = DateTime.Now;
            dpEndDate.SelectedDate = DateTime.Now.AddDays(7);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtLocation.Text))
            {
                MessageBox.Show("Заполните обязательные поля", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtRequiredPromoters.Text, out int required))
            {
                required = 1;
            }

            if (!decimal.TryParse(txtBudget.Text, out decimal budget))
            {
                budget = 0;
            }

            var promotion = new Promotion
            {
                Id = Database.GetNextPromotionId(),
                Name = txtName.Text,
                Description = txtDescription.Text,
                Location = txtLocation.Text,
                StartDate = dpStartDate.SelectedDate ?? DateTime.Now,
                EndDate = dpEndDate.SelectedDate ?? DateTime.Now.AddDays(7),
                RequiredPromoters = required,
                Budget = budget,
                CreatedBy = _supervisorLogin,
                Status = "Active"
            };

            Database.AddPromotion(promotion);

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