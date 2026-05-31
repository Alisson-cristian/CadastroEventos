using CadastroEventos.Models;

namespace CadastroEventos;

public partial class ResumoEventoPage : ContentPage
{
    public ResumoEventoPage(Evento evento)
    {
        InitializeComponent();

        lblNome.Text = $"Evento: {evento.NomeEvento}";
        lblInicio.Text = $"Início: {evento.DataInicio:dd/MM/yyyy}";
        lblTermino.Text = $"Término: {evento.DataTermino:dd/MM/yyyy}";
        lblDuracao.Text = $"Duração: {evento.Duracao.Days} dias";
        lblParticipantes.Text = $"Participantes: {evento.NumeroParticipantes}";
        lblLocal.Text = $"Local: {evento.LocalEvento}";
        lblCustoParticipante.Text = $"Custo por Participante: R$ {evento.CustoPorParticipante:F2}";
        lblCustoTotal.Text = $"Custo Total: R$ {evento.CustoTotal:F2}";
    }
}