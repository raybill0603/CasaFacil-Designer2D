using System.Linq;
using System.Web.Http;
using DiseñadorCasas2D.Api.Models;
using DiseñadorCasas2D.Domain.Entities;
using DiseñadorCasas2D.Infrastructure.Context;

namespace DiseñadorCasas2D.Api.Controllers
{
    public class HabitacionesController : ApiController
    {
        private readonly DesignerDbContext _ctx = new DesignerDbContext();

        [HttpGet]
        public IHttpActionResult Get(int? casaId = null)
        {
            var q = _ctx.Habitaciones.AsQueryable();
            if (casaId.HasValue) q = q.Where(h => h.CasaId == casaId.Value);

            var data = q.Select(h => new HabitacionDto
            {
                Id = h.Id,
                CasaId = h.CasaId,
                Nombre = h.Nombre,
                Ancho = h.Ancho,
                Largo = h.Largo
            }).ToList();

            return Ok(data);
        }

        [HttpPost]
        public IHttpActionResult Post([FromBody] HabitacionDto dto)
        {
            if (dto == null) return BadRequest("Body vacío.");
            if (dto.CasaId <= 0) return BadRequest("CasaId requerido.");
            if (!_ctx.Casas.Any(c => c.Id == dto.CasaId))
                return BadRequest("La casa indicada no existe.");

            var e = new Habitacion
            {
                CasaId = dto.CasaId,      // <- ASIGNA FK EXPLÍCITA
                Nombre = dto.Nombre,
                Ancho = dto.Ancho,
                Largo = dto.Largo
            };

            _ctx.Habitaciones.Add(e);
            _ctx.SaveChanges();
            return Created($"api/habitaciones/{e.Id}", new { Id = e.Id });
        }

        [HttpDelete]
        public IHttpActionResult Delete(int id)
        {
            var e = _ctx.Habitaciones.Find(id);
            if (e == null) return NotFound();

            _ctx.Habitaciones.Remove(e);
            _ctx.SaveChanges();
            return Ok();
        }
    }
}
