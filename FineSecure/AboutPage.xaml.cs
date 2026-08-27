namespace assessment2526;

public partial class AboutPage : ContentPage
{
    public AboutPage()
    {
        InitializeComponent();
    }

    
    private async void TextTo_speech(object sender, EventArgs e)
    {
        // Access the label's text using the x:Name we fixed in XAML
        string textToRead = description.Text;

        // Ensure the string isn't empty before trying to speak
        if (!string.IsNullOrWhiteSpace(textToRead))
        {
            // Trigger the native Text-to-Speech engine
            await TextToSpeech.Default.SpeakAsync(textToRead);
        }
    }

    private async void LearnMore_Clicked(object sender, EventArgs e)
    {
        // The specific location data for Nationwide Building Society in Manchester
        string locationName = "Nationwide Building Society";
        string address = "74-76 Market St, Manchester M1 1PN";
        double latitude = 53.4822624;
        double longitude = -2.2409322;

        // Display the information in an in-app popup
        await DisplayAlert(
            locationName,
            $"Address: {address}\n\nLatitude: {latitude}\nLongitude: {longitude}",
            "Close");
    }
}