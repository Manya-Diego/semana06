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

        private void btnEncriptar_Click(object sender, RoutedEventArgs e)
        {
            string clave = txtClave.Text.Trim();
            if (clave == "")
            {
                MessageBox.Show("Ingresa una clave para encriptar.", "Dato requerido");
                return;
            }

            string encriptada = "";

            for (int i = clave.Length - 1; i >= 0; i--)
            {
                string letraTexto = clave.Substring(i, 1);
                char caracter = char.Parse(letraTexto);
                char caracterCifrado = (char)(caracter + 3);
                encriptada += caracterCifrado;
            }

            lblClaveEncriptada.Text = encriptada;
            lblDetalle.Text = $"Longitud: {clave.Length} caracteres  •  Cifrado invertido (+3 ASCII)";
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtClave.Text = "";
            lblClaveEncriptada.Text = "---";
            lblDetalle.Text = "Longitud: 0 caracteres";
        }
    }
}