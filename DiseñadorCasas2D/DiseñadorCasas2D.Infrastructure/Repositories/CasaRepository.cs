using System.Collections.Generic;
using DiseñadorCasas2D.Domain.Entities;

namespace DiseñadorCasas2D.Infrastructure.Repositories
{
    public class CasaRepository
    {
        private readonly List<Casa> _casas = new List<Casa>();

        public void AgregarCasa(Casa casa)
        {
            _casas.Add(casa);
        }

        public List<Casa> ObtenerCasas()
        {
            return _casas;
        }
    }
}
