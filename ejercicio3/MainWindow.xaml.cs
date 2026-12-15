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

        private void btnListar_Click(object sender, RoutedEventArgs e)
        {
            lstTodos.Items.Clear();

            string texto = txtCadena.Text.Trim();
            string[] nombres = texto.Split(' ');

            foreach (string nombre in nombres)
            {
                if (!string.IsNullOrWhiteSpace(nombre))
                {
                    lstTodos.Items.Add(nombre);
                }
            }

            lblTotalTodos.Text = $"{lstTodos.Items.Count}";
        }

        private void btnPasar_Click(object sender, RoutedEventArgs e)
        {
            lstFiltrados.Items.Clear();

            string letra = txtLetra.Text.Trim().ToUpper();
            if (letra == "")
            {
                MessageBox.Show("Ingresa una letra inicial para filtrar.", "Dato requerido");
                return;
            }

            foreach (string nombre in lstTodos.Items)
            {
                if (nombre.ToUpper().StartsWith(letra))
                {
                    lstFiltrados.Items.Add(nombre);
                }
            }

            lblTotalFiltrados.Text = $"{lstFiltrados.Items.Count}";
        }
    }
}