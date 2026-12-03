using System.Collections.ObjectModel;

namespace NotatkiMobilne;

public partial class MainPage : ContentPage
{
    public ObservableCollection<string> Notatki { get; } =
        new ObservableCollection<string>
        {
            "Zdać u Pana Mąki ;)",
            "Zdać klasę",
            "Napisać maturę"
        };

    public MainPage()
    {
        InitializeComponent();

        NotatkiList.ItemsSource = Notatki;
    }

    private void Dodaj_Clicked(object sender, EventArgs e)
    {
        string tekst = NotatkaEntry.Text?.Trim();

        if (!string.IsNullOrWhiteSpace(tekst))
        {
            Notatki.Add(tekst);
            NotatkaEntry.Text = string.Empty;
        }
    }
}
