using System.Linq;
using System.Web.Http;
using System.Data.Entity;
using DiseñadorCasas2D.Api.Models;
using DiseñadorCasas2D.Domain.Entities;
using DiseñadorCasas2D.Infrastructure.Context;

namespace DiseñadorCasas2D.Api.Controllers
{
    public class CasasController : ApiController
    {
        private readonly DesignerDbContext _ctx = new DesignerDbContext();

        [HttpGet]
        public IHttpActionResult Get()
        {
            var data = _ctx.Casas
                .Include(c => c.Habitaciones)
                .Select(c => new CasaDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    AreaTotalM2 = c.Habitaciones.Select(h => h.Ancho * h.Largo).DefaultIfEmpty(0).Sum()
                }).ToList();

            return Ok(data);
        }

        [HttpPost]
        public IHttpActionResult Post([FromBody] CasaDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Nombre))
                return BadRequest("Nombre requerido.");

            var e = new Casa { Nombre = dto.Nombre };
            _ctx.Casas.Add(e);
            _ctx.SaveChanges();

            // Devuelve el Id para que el front lo use como CasaId al crear habitaciones
            return Created($"api/casas/{e.Id}", new { Id = e.Id });
        }

        [HttpDelete]
        public IHttpActionResult Delete(int id)
        {
            var casa = _ctx.Casas.Include(c => c.Habitaciones).SingleOrDefault(c => c.Id == id);
            if (casa == null) return NotFound();

            _ctx.Habitaciones.RemoveRange(casa.Habitaciones);
            _ctx.Casas.Remove(casa);
            _ctx.SaveChanges();
            return Ok();
        }
    }
}
