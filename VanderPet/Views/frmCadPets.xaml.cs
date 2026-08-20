namespace VanderPet.Views;

public partial class frmCadPets : ContentPage
{
	public frmCadPets()
	{
		InitializeComponent();
	}

	private async void voltarFrmPrincipal(object sender, EventArgs e)
	{
        await Navigation.PopAsync();
    }
}