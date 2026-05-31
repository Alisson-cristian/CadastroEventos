namespace CadastroEventos.Models
{
    public class Evento
    {
        public string NomeEvento { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public int? NumeroParticipantes { get; set; }
        public string LocalEvento { get; set; }
        public decimal? CustoPorParticipante { get; set; }

        public TimeSpan Duracao
        {
            get
            {
                return DataTermino - DataInicio;
            }
        }

        public decimal CustoTotal
        {
            get
            {
                return (NumeroParticipantes ?? 0) * (CustoPorParticipante ?? 0);
            }
        }
    }
}