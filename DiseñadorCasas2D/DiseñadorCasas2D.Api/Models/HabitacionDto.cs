namespace DiseñadorCasas2D.Api.Models
{
    public class HabitacionDto
    {
        public int Id { get; set; }
        public int CasaId { get; set; }
        public string Nombre { get; set; }
        public double Ancho { get; set; }
        public double Largo { get; set; }
    }
}

