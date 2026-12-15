using System;
using System.Windows;

namespace WpfApplication1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMonto.Text) || dpVencimiento.SelectedDate == null || dpPago.SelectedDate == null)
            {
                MessageBox.Show("Ingresa el monto y selecciona ambas fechas.", "Datos incompletos");
                return;
            }

            double monto = double.Parse(txtMonto.Text);
            DateTime fchVen = dpVencimiento.SelectedDate.Value;
            DateTime fchPago = dpPago.SelectedDate.Value;

            int diasMora = fchPago.Subtract(fchVen).Days;
            if (diasMora < 0)
            {
                diasMora = 0;
            }

            double porcentajeMora = diasMora * 0.5;
            double moraSoles = monto * (porcentajeMora / 100.0);
            double montoTotal = monto + moraSoles;

            lblDiasMora.Text = $"{diasMora} días";
            lblMoraPorcentaje.Text = $"{porcentajeMora:F2} %";
            lblMoraSoles.Text = $"S/ {moraSoles:F2}";
            lblMontoTotal.Text = $"S/ {montoTotal:F2}";
        }

        private void btnNuevo_Click(object sender, RoutedEventArgs e)
        {
            txtCliente.Text = "";
            txtMonto.Text = "";
            dpVencimiento.SelectedDate = null;
            dpPago.SelectedDate = null;

            lblDiasMora.Text = "0 días";
            lblMoraPorcentaje.Text = "0.00 %";
            lblMoraSoles.Text = "S/ 0.00";
            lblMontoTotal.Text = "S/ 0.00";
        }

        private void btnFinalizar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}