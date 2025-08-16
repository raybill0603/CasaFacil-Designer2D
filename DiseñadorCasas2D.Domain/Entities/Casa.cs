using System.Collections.Generic;

namespace DiseñadorCasas2D.Domain.Entities
{
    public class Casa
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Habitacion> Habitaciones { get; set; }
            = new List<Habitacion>();
    }
}

