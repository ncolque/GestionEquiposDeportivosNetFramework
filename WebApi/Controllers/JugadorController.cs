using System.Collections.Generic;
using System.Web.Http;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers
{
    public class JugadorController : ApiController
    {
        public List<Jugador> GetListar()
        {
            return JugadorData.Listar();
        }
    }
}
