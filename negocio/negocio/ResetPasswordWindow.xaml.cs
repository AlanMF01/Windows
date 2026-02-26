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

namespace negocio
{
    public partial class ResetPasswordWindow : Window
    {
        // Recibimos referencia a la ventana principal
        private MainWindow main;

        private const string ADMIN_KEY = "admin123"; // cámbiala

        public ResetPasswordWindow(MainWindow mainWindow)
        {
            InitializeComponent();
            main = mainWindow;
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            if (txtAdminKey.Password != ADMIN_KEY)
            {
                MessageBox.Show("Clave de administrador incorrecta");
                return;
            }

            if (txtUsuarioReset.Text != main.UsuarioActual)
            {
                MessageBox.Show("Usuario no encontrado");
                return;
            }

            main.ActualizarPassword(txtNuevaPassReset.Password);
            MessageBox.Show("Contraseña restablecida");
            Close();
        }
    }
}
