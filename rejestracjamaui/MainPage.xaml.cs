using System.ComponentModel.Design;

namespace rejestracjamaui
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void confirm(object? sender, EventArgs e)
        {
            var Email = email.Text;
            var Password = password.Text;
            var Secondarypassword = secondarypassword.Text;
            if (Email.Contains("@") && Password == Secondarypassword)
            {
                alert.Text = $"Witaj {Email}";
                alert.IsVisible = true;
            }
            else
            {
                alert.Text = $"Nieprawidłowy adres e-mail";
                alert.IsVisible = true;
            }
            if(Password != Secondarypassword)
            {
                alert.Text = $"Hasła się różnią";
                alert.IsVisible = true;
            }
        }
    }
}
