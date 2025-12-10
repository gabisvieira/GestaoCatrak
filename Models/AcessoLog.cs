using System.ComponentModel.DataAnnotations;

namespace GestaoCatrak.Models
{
    public class AcessoLog
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public Aluno? Aluno { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? Data { get; set; }

        [DisplayFormat(DataFormatString = "{0:HH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? Entrada { get; set; }

        [DisplayFormat(DataFormatString = "{0:HH:mm}", ApplyFormatInEditMode = true)]
        public DateTime Saida { get; set; }

        public bool Atrasado { get; set; }

        public void RegistrarEntrada(DateTime horarioEntrada, TimeSpan horarioLimite)
        {
            Entrada = horarioEntrada;
            Atrasado = horarioEntrada.TimeOfDay > horarioLimite;
        }

        public void RegistrarSaida(DateTime horarioSaida)
        {
            Saida = horarioSaida;
        }
    }
}
