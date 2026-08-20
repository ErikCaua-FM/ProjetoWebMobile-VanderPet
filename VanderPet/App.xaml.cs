using Microsoft.Extensions.DependencyInjection;
using Microsoft.Windows.Widgets.Providers;
using VanderPet.Models;

namespace VanderPet
{
    public partial class App : Application
    {

        public List<Racas> listaMamiferos = new List<Racas>
        {
            new Racas()
            {
                Id = 1,
                Raca = "Cachorro"
            },
            new Racas()
            {
                Id= 2,
                Raca = "Gato"
            },
            new Racas()
            {
                Id = 3,
                Raca = "Bovino"
            },
            new Racas()
            {
                Id = 4,
                Raca = "Suíno"
            },
            new Racas()
            {
                Id = 5,
                Raca = "Equíno"
            }
        };

        public List<Racas> listaAves = new List<Racas>
        {
            new Racas()
            {
                Id = 1,
                Raca = "Papagaio"
            },
            new Racas()
            {
                Id = 2,
                Raca = "Galinha"
            },
            new Racas()
            {
                Id = 3,
                Raca = "Calupsita"
            }
        };

        public List<Racas> listaRepteis = new List<Racas>
        {
            new Racas()
            {
                Id = 1,
                Raca = "Iguana"
            },
            new Racas()
            {
                Id = 2,
                Raca = "Lagarto"
            },
            new Racas()
            {
                Id = 3,
                Raca = "Cobra"
            },
            new Racas()
            {
                Id = 4,
                Raca = "Jacaré"
            }
        };
        public List<Servicos> listaServicos = new List<Servicos>
        {
            new Servicos()
            {
                Id = 1,
                Servico = "Banho pequeno",
                Preco = 60.00,
                Tempo = 0.5
            },
            new Servicos()
            {
                Id = 2,
                Servico = "Banho grande",
                Preco = 100.00,
                Tempo = 1
            }
        };
        public List<Especies> listaEspecies = new List<Especies>
        {
            new Especies()
            {
                Id = 1,
                Especie = "Mamífero"
            },
            new Especies()
            {
                Id= 2,
                Especie = "Aves"
            },
            new Especies()
            {
                Id = 3,
                Especie = "Répteis"
            }
        };
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new Views.frmPrincipal());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);
            window.Height = 812;
            window.Width = 375;
            return window;
        }
    }
}