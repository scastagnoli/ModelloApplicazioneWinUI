
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ModelloApplicazione
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void txtNome_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            txtStato.Text = "Nome: " + txtNome.Text;
        }

        private async void btnSaluta_Click(
            object sender, RoutedEventArgs e)
        {
            ContentDialog finestra = new ContentDialog();

            finestra.Title = "Saluto";
            finestra.Content = "Ciao " + txtNome.Text + "!";
            finestra.CloseButtonText = "OK";
            finestra.XamlRoot = this.XamlRoot;

            txtOutput.Text += txtNome.Text + "\n";

            await finestra.ShowAsync();
        }

        private async void Informazioni_Click(
            object sender, RoutedEventArgs e)
        {
            ContentDialog finestra = new ContentDialog();

            finestra.Title = "Informazioni";
            finestra.Content = "Modello applicazione WinUI\n"
                             + "Versione 1.0";
            finestra.CloseButtonText = "OK";
            finestra.XamlRoot = this.XamlRoot;

            await finestra.ShowAsync();
        }

        private void Esci_Click(
            object sender, RoutedEventArgs e)
        {
            Application.Current.Exit();
        }
    }
}
