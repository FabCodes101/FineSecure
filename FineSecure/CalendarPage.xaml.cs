using System.Linq;
using System.Collections.ObjectModel;
using Microsoft.Maui.Media; // Required for Text-to-Speech
using System.Threading.Tasks;

namespace assessment2526;

public partial class CalendarPage : ContentPage
{
    // ObservableCollection automatically updates the UI when items are added or removed
    public ObservableCollection<BillNote> SavedBills { get; set; } = new ObservableCollection<BillNote>();

    public CalendarPage()
    {
        InitializeComponent();

        // Tell the CollectionView in XAML to get its data from our SavedBills list
        BillsCollectionView.ItemsSource = SavedBills;
    }

    // Notice we changed this to "async void" so we can await the Text-to-Speech
    private async void OnAddBillClicked(object sender, EventArgs e)
    {

        // Check if the user actually typed something
        if (string.IsNullOrWhiteSpace(BillNoteEntry.Text))
        {
            await DisplayAlert("Hold up!", "Please enter a note for the bill.", "OK");
            return;
        }

        // Create a new bill object from the UI inputs
        var newBill = new BillNote
        {
            Date = BillDatePicker.Date,
            Note = BillNoteEntry.Text
        };

        // Add it to tracking list
        SavedBills.Add(newBill);

        // Sort the list so upcoming bills show in order
        var sortedBills = SavedBills.OrderBy(b => b.Date).ToList();
        SavedBills.Clear();
        foreach (var bill in sortedBills)
        {
            SavedBills.Add(bill);
        }

        // Clear the text entry so it's ready for the next bill
        BillNoteEntry.Text = string.Empty;

        // The device will read this string out loud to the user
        await TextToSpeech.Default.SpeakAsync($"Bill for {newBill.Note} saved for {newBill.Date.ToString("MMMM dd")}.");
    }
}

// A simple data model to hold the details of each bill
public class BillNote
{
    public DateTime Date { get; set; }
    public string Note { get; set; } = string.Empty;
}