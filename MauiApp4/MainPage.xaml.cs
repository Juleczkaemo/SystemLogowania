namespace MauiApp4
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnLoginClicked(object sender, EventArgs e)
        {
            string login = LoginEntry.Text;
            string password = PasswordEntry.Text;
            if (login == "admin" && password == "pass123")
            {
                MessageLabel.Text = $"Zalogowano poprawnie przy probie nr {count + 1}";
            }
            else
            {
                count++;
                if (count >= 3)
                {
                    MessageLabel.Text = "Konto zablokowane";
                    LoginButton.IsEnabled = false;
                }
                else
                {
                    int left = 3 - count;
                    MessageLabel.Text = $"Bledny login lub haslo. Pozostalo {left} prob";
                }
            }
        }
    }
}
