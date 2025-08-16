using System.Web.Http;

namespace DiseñadorCasas2D.Api.Controllers
{
    public class PingController : ApiController
    {
        [HttpGet, Route("api/ping")]
        public IHttpActionResult Get() => Ok("pong");
    }
}

