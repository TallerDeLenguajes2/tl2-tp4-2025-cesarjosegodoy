using Microsoft.AspNetCore.Mvc;
using MiWebAPI.AcDatosCliente;
using MiWebAPI.AcDatosCadeteria;
using MiWebAPI.AcDatosPedidos;
using MiWebAPI.ModelsPedidos;



namespace MiWebAPI.Controllers;

///<summary>
///Controlador para gestionar pedidos.
///</summary>

[ApiController]
[Route("api4/{controller}")]

public class PedidosController : ControllerBase
{

    private AccesoADatosPedidos ADPedidos;

    ///<summary>
    ///Constructor Clase Pedidos
    ///</summary>

    public PedidosController()
    {
        ADPedidos = new AccesoADatosPedidos();

        //Esto es el Constructor de la Clase

    }

    /// <summary>Lista todos los Pedidos.</summary>
    [HttpGet]
    public IActionResult GetPedidos()
    {
        var Pedidos = ADPedidos.GetAll();
        return Ok(Pedidos);

    }

    ///<summary>Genera un Pedido Nuevo</summary>
    ///<returns>200 OK - Listado completo de Pedidos </returns>
    [HttpPost]
    public IActionResult CrearPedido([FromBody] Pedido pedido)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var pedidoCreado = ADPedidos.AddPedido(pedido);

        return CreatedAtAction(nameof(GetPedidos), new { id = pedidoCreado.Nro }, pedidoCreado);
    }

    /// <summary>Lista un pedido por su Nro.</summary>
    [HttpGet("{id}")]
    public IActionResult GetPedido(int nro)
    {
        var pedido = ADPedidos.GetById(nro);
        if (pedido is null) return NotFound();

        return Ok(pedido);
    }

    /// <summary>
    /// Asigna un cadete a un pedido.
    /// </summary>
    [HttpPut("{nro}/asignar/{idCadete}")]
    public IActionResult AsignarPedidoACadete(int nro, int idCadete)
    {
        var asignado = ADPedidos.AsignarCadete(nro, idCadete);
        if (!asignado)
            return BadRequest(new { mensaje = "No se pudo asignar el cadete. Verifique que el pedido exista y esté pendiente." });

        return Ok(new { mensaje = "Pedido asignado al cadete correctamente." });
    }

    /// <summary>
    /// Cambia el cadete asignado a un pedido existente.
    /// </summary>
    [HttpPut("{nro}/cambiar-cadete/{nuevoIdCadete}")]
    public IActionResult CambiarCadeteDePedido(int nro, int nuevoIdCadete)
    {
        var cambiado = ADPedidos.CambiarCadete(nro, nuevoIdCadete);
        if (!cambiado)
            return NotFound(new { mensaje = "No se pudo cambiar el cadete. Pedido inexistente." });

        return Ok(new { mensaje = "Cadete reasignado correctamente al pedido." });
    }

    /// <summary>Modifica un Pedido del listado.</summary>
    [HttpPut("{nro}")]
    public IActionResult ModificarPedido(int nro, [FromBody] Pedido pedido)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var pedidoModificado = ADPedidos.UpdatePedido(nro, pedido);
        if (pedidoModificado is false) return NotFound();

        return Ok(new { mensaje = "Pedido modificado con éxito" });
    }


    /// <summary>Modifica el Estado a un Pedido del listado.</summary>
    [HttpPut("{nro}/estado/{nuevoEstado}")]
    public IActionResult CambiarEstado(int nro, Estado nuevoEstado)
    {
        var pedidos = ADPedidos.GetAll();
        var pedido = pedidos.FirstOrDefault(p => p.Nro == nro);
        if (pedido is null) return NotFound();

        pedido.Estadopedido = nuevoEstado;
        ADPedidos.UpdatePedido(nro, pedido);
        return Ok(new { mensaje = $"Estado del pedido #{nro} cambiado a {nuevoEstado}" });
    }


}