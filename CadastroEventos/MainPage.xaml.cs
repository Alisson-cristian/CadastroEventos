using CadastroEventos.Models;

namespace CadastroEventos;

public partial class MainPage : ContentPage
{
    private Evento evento;

    public MainPage()
    {
        InitializeComponent();

        evento = new Evento
        {
            DataInicio = DateTime.Now,
            DataTermino = DateTime.Now
        };

        BindingContext = evento;
    }

    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ResumoEventoPage(evento));
    }
}