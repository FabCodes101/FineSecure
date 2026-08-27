namespace assessment2526
{
    public partial class MainPage : ContentPage
    {
  
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnStartClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync($"///{nameof(NotePage)}");

            ProgressBar progressBar = new ProgressBar { Progress = 0.5 };
            SemanticProperties.SetDescription(progressBar, "Download progress");

      
        }

        private void HapticShortButton_Clicked(object sender, EventArgs e) =>
        HapticFeedback.Default.Perform(HapticFeedbackType.Click);
    } 
}
