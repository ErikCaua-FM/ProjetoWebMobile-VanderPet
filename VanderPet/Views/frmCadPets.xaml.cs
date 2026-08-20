using System.ComponentModel;
using VanderPet.Models;

namespace VanderPet.Views;

public partial class frmCadPets : ContentPage
{
    App PropriedadeApp;
    public frmCadPets()
	{
		InitializeComponent();
        dataPickerNascimento.MaximumDate = DateTime.Now;
        PropriedadeApp = (App)Application.Current;
        pickerEspecie.ItemsSource = PropriedadeApp.listaEspecies;
    }

	private async void voltarFrmPrincipal(object sender, EventArgs e)
	{
        await Navigation.PopAsync();
    }

    private void pickerEspecie_SelectedIndexChanged(object sender, EventArgs e)
    {
        Especies especieSelecionada = pickerEspecie.SelectedItem as Especies;

        if (especieSelecionada == null)
            return;

        if (especieSelecionada.Especie == "Mamífero")
        {
            pickerRaca.ItemsSource = PropriedadeApp.listaMamiferos;
        }
        else if (especieSelecionada.Especie == "Aves")
        {
            pickerRaca.ItemsSource = PropriedadeApp.listaAves;
        }
        else if (especieSelecionada.Especie == "Répteis")
        {
            pickerRaca.ItemsSource = PropriedadeApp.listaRepteis;
        }
    }

    private void dataPickerNascimento_DateSelected(object sender, EventArgs e) 
    {
        DateTime dataNascimento = dataPickerNascimento.Date.Value;
        DateTime hoje = DateTime.Today;

        int idade = hoje.Year - dataNascimento.Year;

        if (dataNascimento.Date > hoje.AddYears(-idade))
        {
            idade--;
        }

        idadeCalculada.Text = $"{idade} anos";
    }
}