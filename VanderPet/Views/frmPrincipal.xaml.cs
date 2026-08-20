namespace VanderPet.Views;

public partial class frmPrincipal : ContentPage
{
	public frmPrincipal()
	{
        InitializeComponent();
	}

	private async void abrirCadPets(object sender, EventArgs e)
	{
        await Navigation.PushAsync(new frmCadPets());
    }
}