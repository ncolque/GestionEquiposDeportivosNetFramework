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

        public async Task<IHttpActionResult> Get()
        {
            List<Jugador> jugadores = await _jugadorData.Listar();

            if (jugadores.Count == 0)
            {
                return NotFound();
            }
            return Ok(jugadores);
        }

        public async Task<IHttpActionResult> Get(long Id)
        {
            Jugador jugador = await _jugadorData.Obtener(Id);
            if (jugador == null)
            {
                return NotFound();
            }
            return Ok(jugador);
        }

        public async Task<IHttpActionResult> Post([FromBody] Jugador jugador)
        {
            bool resp = await _jugadorData.Crear(jugador);
            if (!resp)
            {
                return BadRequest();
            }
            return Ok();
        }

        public async Task<IHttpActionResult> Put([FromBody] Jugador jugador)
        {
            bool resp = await _jugadorData.Editar(jugador);
            if (!resp)
            {
                return NotFound();
            }
            return Ok();
        }

        public async Task<IHttpActionResult> Delete(long Id)
        {
            bool resp = await _jugadorData.Eliminar(Id);
            if (!resp)
            {
                return NotFound();
            }
            return Ok();
        }


    }
}
