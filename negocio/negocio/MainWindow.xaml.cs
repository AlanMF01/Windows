using System.Windows;
using System.Windows.Input;

namespace negocio
{
    public partial class MainWindow : Window
    {
        private string usuarioGuardado = "admin";
        private string passwordGuardado = "1234";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (txtUsuario.Text == usuarioGuardado &&
                txtPassword.Password == passwordGuardado)
            {
                MessageBox.Show("Acceso correcto");
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
        }

        private void BtnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            if (txtNuevaPassword.Password != txtConfirmarPassword.Password)
            {
                MessageBox.Show("Las contraseñas no coinciden");
                return;
            }

            usuarioGuardado = txtNuevoUsuario.Text;
            passwordGuardado = txtNuevaPassword.Password;

            MessageBox.Show("Usuario registrado correctamente");
        }

        private void OlvidePassword_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ResetPasswordWindow win = new ResetPasswordWindow(this);
            win.Owner = this;
            win.ShowDialog();
        }

        public string UsuarioActual => usuarioGuardado;

        public void ActualizarPassword(string nueva)
        {
            passwordGuardado = nueva;
        }
        private bool passwordVisible = false;

        private void TogglePassword_Click(object sender, RoutedEventArgs e)
        {
            if (passwordVisible)
            {
                txtPassword.Password = txtPasswordVisible.Text;
                txtPasswordVisible.Visibility = Visibility.Collapsed;
                txtPassword.Visibility = Visibility.Visible;
            }
            else
            {
                txtPasswordVisible.Text = txtPassword.Password;
                txtPassword.Visibility = Visibility.Collapsed;
                txtPasswordVisible.Visibility = Visibility.Visible;
            }

            passwordVisible = !passwordVisible;
        }

        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (!passwordVisible)
                txtPasswordVisible.Text = txtPassword.Password;
        }

    }
}