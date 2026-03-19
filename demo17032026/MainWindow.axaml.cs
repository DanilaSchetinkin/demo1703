using Avalonia.Controls;
using demo17032026.Models;
using System.Linq;

namespace demo17032026
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var ctx = new SchetinkinContext();
            var user = ctx.Users.FirstOrDefault(x => x.Login == LoginBox.Text && x.Password == PasswordBox.Text);

            if (user != null)
            {
                ProductWindow productWindow = new ProductWindow(user);
                productWindow.Show();
                this.Close();
            }
            else
            {
                ErrorWindow errorWindow = new ErrorWindow();
                errorWindow.Show();
            }
        }

        private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ProductWindow productWindow = new ProductWindow();
            productWindow.Show();
            this.Close();
        }
    }
}