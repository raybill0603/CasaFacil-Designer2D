namespace DiseñadorCasas2D.Domain.Entities
{
    public class Habitacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Ancho { get; set; }
        public double Largo { get; set; }

        // FK explícita
        public int CasaId { get; set; }
        public virtual Casa Casa { get; set; }
    }
}




