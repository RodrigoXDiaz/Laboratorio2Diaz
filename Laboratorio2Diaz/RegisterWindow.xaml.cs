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

namespace Laboratorio2Diaz
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void BtnCrear_Click(object sender, RoutedEventArgs e)
        {
            // Guardar en memoria (simulación)
            FakeDB.Usuario = txtUser.Text;
            FakeDB.Password = txtPassword.Password;

            MessageBox.Show($"Usuario {txtUser.Text} registrado exitosamente!",
                "Registro", MessageBoxButton.OK, MessageBoxImage.Information);

            // Volver al login
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }
    }
}
