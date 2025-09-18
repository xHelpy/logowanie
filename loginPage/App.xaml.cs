namespace loginPage
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }


        protected override Window CreateWindow(IActivationState activationState) =>
          new Window(new AppShell())
          {
              Width = 500,
              Height = 1000,
          };
    }
}