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

        private void btnCronogramar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPaciente.Text))
            {
                MessageBox.Show("Ingresa el nombre del paciente.", "Dato requerido");
                return;
            }

            string paciente = txtPaciente.Text.Trim();
            string tratamiento = cmbTratamiento.Text;
            string pieza = cmbPieza.Text;

            DateTime fecha = calFecha.SelectedDate ?? DateTime.Today;
            string fechaCorta = fecha.ToShortDateString();

            lstCitas.Items.Add($"[{fechaCorta}]  {paciente}  •  {tratamiento} ({pieza})");

            txtPaciente.Text = "";
            cmbTratamiento.SelectedIndex = 0;
            cmbPieza.SelectedIndex = 0;
        }
    }
}