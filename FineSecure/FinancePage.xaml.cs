using System.Globalization;

namespace assessment2526;

public partial class FinancePage : ContentPage
{
    public FinancePage()
    {
        InitializeComponent();
    }

    public void OnCalculateClicked(object sender, EventArgs e)
    {
        

        // 1. Get values from entries (defaults to 0 if empty or invalid)
        double salary = GetValue(SalaryEntry.Text);
        double Bills = GetValue(BillsEntry.Text);
        double subs = GetValue(SubsEntry.Text);
      
        double groceries = GetValue(GroceriesEntry.Text);
        double car = GetValue(CarEntry.Text);

        // 2. Perform calculation
        double totalExpenses = subs + Bills + groceries + car;
        double savings = salary - totalExpenses;

        // 3. Update the UI
        ResultLabel.Text = savings.ToString("C", new CultureInfo("en-GB"));

        // 4. Color coding: Red if negative, Green if positive
        if (savings < 0)
        {
            ResultLabel.TextColor = Colors.Red;
        }
        else
        {
            ResultLabel.TextColor = Colors.Green;
        }
    }

    // Helper method to safely convert text to numbers
    private double GetValue(string input)
    {
        if (double.TryParse(input, out double result))
        {
            return result;
        }
        return 0;
    }
}