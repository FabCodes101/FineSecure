using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Devices; // Added for Flashlight API
using System.Linq;
using System.Threading.Tasks;

namespace assessment2526;

public partial class NotePage : ContentPage
{
    string _fileName = Path.Combine(FileSystem.AppDataDirectory, "user_account.txt");

    public NotePage()
    {
        InitializeComponent();
    }

    // flashlight to aalert user of log in ---
    private async Task TriggerFlashlight(int flashes)
    {
        try
        {
            for (int i = 0; i < flashes; i++)
            {
                await Flashlight.Default.TurnOnAsync();
                await Task.Delay(1000); // Turns on for 1 second
                await Flashlight.Default.TurnOffAsync();

                if (i < flashes - 1)
                {
                    await Task.Delay(500); // 0.5 second pause between flashes
                }
            }
        }
        catch (Exception)
        {
            // Fails silently if the device doesn't have a flashlight (like an emulator) 
            // or if permissions are missing, preventing the app from crashing.
        }
    }

    // CREATE ACCOUNT
    public async void OnSignUpClicked(object sender, EventArgs e)
    {
        // Triggers 2 flashes
        _ = TriggerFlashlight(2);

        string email = await DisplayPromptAsync(
            "Create Account",
            "Enter your email:",
            "Next",
            "Cancel",
            "Email");

        if (string.IsNullOrWhiteSpace(email))
        {
            return;
        }

        string password = await DisplayPromptAsync(
            "Create Account",
            "Password must contain at least:\n1 uppercase letter\n1 number\n\nEnter password:",
            "Next",
            "Cancel",
            "Password");

        if (string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        bool hasUppercase = password.Any(char.IsUpper);
        bool hasNumber = password.Any(char.IsDigit);

        if (!hasUppercase || !hasNumber)
        {
            await DisplayAlert("Weak Password", "Password must contain at least 1 uppercase letter and 1 number.", "OK");
            return;
        }

        string confirmPassword = await DisplayPromptAsync(
            "Create Account",
            "Re-enter your password:",
            "Create",
            "Cancel",
            "Confirm Password");

        if (string.IsNullOrWhiteSpace(confirmPassword))
        {
            return;
        }

        if (password != confirmPassword)
        {
            await DisplayAlert("Error", "Passwords do not match.", "OK");
            return;
        }

        string accountData = $"{email}|{password}";
        File.WriteAllText(_fileName, accountData);

        await DisplayAlert("Success", "Sign up successful", "OK");
    }

    // LOG IN
    public async void OnLoginClicked(object sender, EventArgs e)
    {

        // Triggers 1 flash
        _ = TriggerFlashlight(1);

        if (string.IsNullOrWhiteSpace(EmailEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Missing Info", "Please enter your email and password.", "OK");
            return;
        }

        if (!File.Exists(_fileName))
        {
            await DisplayAlert("Error", "No account found. Please sign up first.", "OK");
            return;
        }

        string savedData = File.ReadAllText(_fileName);
        string[] parts = savedData.Split('|');

        if (parts.Length == 2 && parts[0] == EmailEntry.Text && parts[1] == PasswordEntry.Text)
        {
            await DisplayAlert("Success", "Login successful, you can now start budgeting", "OK");
            // Navigate to finance page 
            await Navigation.PushAsync(new FinancePage());

        }
        else
        {
            await DisplayAlert("Error", "Invalid email or password.", "OK");
      
        }

       
    }

    // DELETE ACCOUNT
    public async void OnDeleteClicked(object sender, EventArgs e)
    {
        // Triggers 3 flashes
        _ = TriggerFlashlight(3);

        bool confirm = await DisplayAlert(
            "Delete Account",
            "Are you sure you want to delete it?",
            "Yes",
            "No");

        if (!confirm)
        {
            return;
        }

        if (File.Exists(_fileName))
        {
            File.Delete(_fileName);
            EmailEntry.Text = string.Empty;
            PasswordEntry.Text = string.Empty;

            await DisplayAlert("Deleted", "Account has been removed.", "OK");
        }
        else
        {
            await DisplayAlert("Error", "No account found to delete.", "OK");
        }
    }
}