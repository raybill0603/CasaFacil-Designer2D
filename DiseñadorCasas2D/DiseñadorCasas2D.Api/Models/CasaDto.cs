namespace DiseñadorCasas2D.Api.Models
{
    public class CasaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        // Opcional (solo lectura)
        public double AreaTotalM2 { get; set; }
    }
}
