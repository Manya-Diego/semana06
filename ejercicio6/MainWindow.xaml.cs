using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void cmbCaso_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lblLado1 == null || lblLado2 == null || lblAngulo == null || lblFormula == null)
            {
                return;
            }

            if (cmbCaso.SelectedIndex == 0)
            {
                lblLado1.Text = "Lado a";
                lblLado2.Text = "Lado b";
                lblAngulo.Text = "Ángulo C (en grados)";
                lblFormula.Text = "Fórmula: Área = 0.5 · a · b · Sen(C)";
            }
            else if (cmbCaso.SelectedIndex == 1)
            {
                lblLado1.Text = "Lado a";
                lblLado2.Text = "Lado c";
                lblAngulo.Text = "Ángulo B (en grados)";
                lblFormula.Text = "Fórmula: Área = 0.5 · a · c · Sen(B)";
            }
            else if (cmbCaso.SelectedIndex == 2)
            {
                lblLado1.Text = "Lado b";
                lblLado2.Text = "Lado c";
                lblAngulo.Text = "Ángulo A (en grados)";
                lblFormula.Text = "Fórmula: Área = 0.5 · b · c · Sen(A)";
            }
        }

        private void btnCalcular_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLado1.Text) || string.IsNullOrWhiteSpace(txtLado2.Text) || string.IsNullOrWhiteSpace(txtAngulo.Text))
            {
                MessageBox.Show("Completa los dos lados y el ángulo en grados.", "Datos incompletos");
                return;
            }

            double lado1 = double.Parse(txtLado1.Text);
            double lado2 = double.Parse(txtLado2.Text);
            double anguloGrados = double.Parse(txtAngulo.Text);

            double radianes = anguloGrados * (Math.PI / 180.0);
            double area = 0.5 * lado1 * lado2 * Math.Sin(radianes);

            lblArea.Text = $"{area:F2} u²";
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtLado1.Text = "";
            txtLado2.Text = "";
            txtAngulo.Text = "";
            lblArea.Text = "0.00 u²";
        }
    }
}