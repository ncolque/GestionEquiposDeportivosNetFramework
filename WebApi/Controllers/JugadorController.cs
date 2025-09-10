using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Routing;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers
{
    public class JugadorController : ApiController
    {
        private readonly JugadorData _jugadorData;

        public JugadorController()
        {
            _jugadorData = new JugadorData();
        }

        public async Task<IHttpActionResult> GetListar()
        {
            List<Jugador> jugadores = await _jugadorData.Listar();

            if (jugadores.Count == 0)
                return NotFound();

            return Ok(jugadores);
        }
    }
}
