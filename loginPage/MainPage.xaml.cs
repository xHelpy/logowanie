namespace loginPage
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        string haslo;
        bool emailCorrect = false;
        string email;
        string haslo2 = "test123";
        bool hasloCorrect = false;
        public MainPage()
        {
            InitializeComponent();
        }

        private void Empty_TextChanged(object sender, TextChangedEventArgs e)
        {
            email = Empty.Text;
        }

        private void Empty2_TextChanged(object sender, TextChangedEventArgs e)
        {
            haslo = Empty2.Text;
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            foreach (var c in email)
            {
                if(c == '@')
                {
                    emailCorrect = true;
                } else
                {
                    emailCorrect = false;
                }
                if (haslo == haslo2)
                {
                    hasloCorrect = true;
                }
                else
                {
                    hasloCorrect = false;
                }
                if (hasloCorrect && emailCorrect)
                {
                    Output.Text = "Witaj: " + email;

                }
                else
                {
                    Output.Text = "Błędne hasło lub email!";
                }
            }
        }
    }
}
