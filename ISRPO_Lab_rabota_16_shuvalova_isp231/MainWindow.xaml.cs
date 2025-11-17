using System.Windows;
using System.Windows.Input;
using System.Data;
using System.Text.RegularExpressions;
using System.Globalization;


namespace ISRPO_Lab_rabota_16_shuvalova_isp231
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ClearControls();
            BindCurrency();
        }
        private void BindCurrency()
        {
            DataTable dtCurrency = new DataTable();
            dtCurrency.Columns.Add("Text");
            dtCurrency.Columns.Add("Value");
            dtCurrency.Rows.Add("--SELECT--");
            dtCurrency.Rows.Add("RUB", 1.2);
            dtCurrency.Rows.Add("INR", 1);
            dtCurrency.Rows.Add("USD", 75);
            dtCurrency.Rows.Add("EUR", 85);
            dtCurrency.Rows.Add("SAR", 20);
            dtCurrency.Rows.Add("POUND", 5);
            dtCurrency.Rows.Add("DEM", 43);

            CmbFromCurrency.ItemsSource = dtCurrency.DefaultView;
            CmbFromCurrency.DisplayMemberPath = "Text";
            CmbFromCurrency.SelectedValuePath = "Value";
            CmbFromCurrency.SelectedIndex = 0;

            CmbToCurrency.ItemsSource = dtCurrency.DefaultView;
            CmbToCurrency.DisplayMemberPath = "Text";
            CmbToCurrency.SelectedValuePath = "Value";
            CmbToCurrency.SelectedIndex = 0;
        }
        private void Convert_Click(object sender, RoutedEventArgs e)
        {
            //if (string.IsNullOrWhiteSpace(txtCurrency.Text))
            //{
            //    MessageBox.Show("Please Enter Amount");
            //    return;
            //}
            //if (CmbFromCurrency.SelectedIndex <= 0 || CmbToCurrency.SelectedIndex <= 0)
            //{
            //    MessageBox.Show("Please Select Currencies");
            //    return;
            //}
            //double amount = double.Parse(txtCurrency.Text);
            //double fromValue = double.Parse
            //    (CmbFromCurrency.SelectedValue.ToString());
            //double toValue = double.Parse
            //    (CmbToCurrency.SelectedValue.ToString());
            //double result = (amount * fromValue) / toValue;
            //lblCurrency.Content = $"{CmbToCurrency.Text} {result:N3}";

            if (string.IsNullOrWhiteSpace(txtCurrency.Text))
            {
                MessageBox.Show("Выберите валюты (из/в)", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!decimal.TryParse(txtCurrency.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount) && !decimal.TryParse(txtCurrency.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            { MessageBox.Show("Неверный формат числа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            decimal fromValue = decimal.Parse(CmbFromCurrency.SelectedValue.ToString());
            decimal toValue = decimal.Parse(CmbToCurrency.SelectedValue.ToString());
            decimal result = (amount*fromValue)/toValue;
            lblCurrency.Content = $"{CmbToCurrency.Text} {result:N3}";
        }
        
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            ClearControls();
        }
        private void ClearControls()
        {
            txtCurrency.Text = string.Empty;
            if (CmbFromCurrency.Items.Count > 0)
                CmbFromCurrency.SelectedIndex = 0;
            if (CmbToCurrency.Items.Count > 0)
                CmbToCurrency.SelectedIndex = 0;
            lblCurrency.Content = "";
            txtCurrency.Focus();
        }
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("^[0-9.,]+$");
            e.Handled = !regex.IsMatch(e.Text);

            var tb = txtCurrency;
            if (!Regex.IsMatch(e.Text, @"^[0-9.,]+$"))
            {
                e.Handled = true;
                return;
            }
            if ((e.Text == "." && tb.Text.Contains(".")) ||
                (e.Text == "," && tb.Text.Contains(",")) ||
                (tb.Text.Contains(",") && e.Text.Contains(",")) ||
                (tb.Text.Contains(".") && e.Text.Contains(".")))
            {
                e.Handled = true;
            }

        }

    }
}