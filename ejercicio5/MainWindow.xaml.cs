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
            if (string.IsNullOrWhiteSpace(txtAngulo.Text))
            {
                MessageBox.Show("Ingresa el ángulo en grados.", "Dato requerido");
                return;
            }

            double anguloGrados = double.Parse(txtAngulo.Text);
            double radianes = anguloGrados * (Math.PI / 180.0);

            if (!string.IsNullOrWhiteSpace(txtHipotenusa.Text))
            {
                double h = double.Parse(txtHipotenusa.Text);
                double xSeno = h * Math.Sin(radianes);
                lblXSeno.Text = $"{xSeno:F2} m";
            }
            else
            {
                lblXSeno.Text = "---";
            }

            if (!string.IsNullOrWhiteSpace(txtAdyacente.Text))
            {
                double ca = double.Parse(txtAdyacente.Text);
                double xTangente = ca * Math.Tan(radianes);
                lblXTangente.Text = $"{xTangente:F2} m";
            }
            else
            {
                lblXTangente.Text = "---";
            }
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtHipotenusa.Text = "";
            txtAdyacente.Text = "";
            txtAngulo.Text = "";
            lblXSeno.Text = "0.00 m";
            lblXTangente.Text = "0.00 m";
        }
    }
}