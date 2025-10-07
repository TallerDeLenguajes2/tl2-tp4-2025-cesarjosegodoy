using Microsoft.AspNetCore.Mvc;
using MiWebAPI.Servicios;
using MiWebAPI.ModeloCadeteria;

namespace MiWebAPI.Controllers
{

    /// <summary> Controlador central que maneja la Cadetería. </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CadeteriaController : ControllerBase
    {
        private readonly CadeteriaServicio Servicio;

        /// <summary> Controlador central que maneja la Cadetería. </summary>
        public CadeteriaController()
        {
            Servicio = new CadeteriaServicio();
        }

        /// <summary>
        /// Obtiene la información completa de la Cadetería con sus cadetes y pedidos.
        /// </summary>
        [HttpGet("datos")]
        public IActionResult GetCadeteriaCompleta()
        {
            var cadeteria = Servicio.CargarCadeteria();
            return Ok(cadeteria);
        }

        /// <summary>
        /// Asigna un pedido a un cadete.
        /// </summary>
        [HttpPost("asignar")]
        public IActionResult AsignarPedido([FromQuery] int pedido_id, [FromQuery] int cadete_id)
        {
            var resultado = Servicio.AsignarPedido(pedido_id, cadete_id);
            if (!resultado) return NotFound("No se encontró el pedido.");
            return Ok("Pedido asignado correctamente.");
        }

        /// <summary>
        /// Reasigna un pedido a otro cadete.
        /// </summary>
        [HttpPut("reasignar")]
        public IActionResult ReasignarPedido([FromQuery] int pedidoId, [FromQuery] int nuevoCadeteId)
        {
            var resultado = Servicio.ReasignarPedido(pedidoId, nuevoCadeteId);
            if (!resultado) return NotFound("No se encontró el pedido.");
            return Ok("Pedido reasignado correctamente.");
        }
    }
}
