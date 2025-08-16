using System.Collections.Generic;
using DiseñadorCasas2D.Domain.Entities;

namespace DiseñadorCasas2D.Infrastructure.Repositories
{
    public class HabitacionRepository
    {
        private readonly List<Habitacion> _habitaciones = new List<Habitacion>();

        public void AgregarHabitacion(Habitacion hab)
        {
            _habitaciones.Add(hab);
        }

        public List<Habitacion> ObtenerTodas()
        {
            return _habitaciones;
        }
    }
}


