using Microsoft.AspNetCore.Mvc;
using MiWebAPI.AcDatosCadete;
using MiWebAPI.ModeloCadete;


namespace MiWebAPI.Controllers;


///<summary>
///Controlador para gestionar cadetes.
///</summary>
[ApiController]
[Route("api2/{controller}")]

public class CadeteController : ControllerBase
{
    private AccesoADatosCadetes ADCadetes;

    ///<summary>
    ///Constructor Cadete
    ///</summary>
    public CadeteController()
    {
        ADCadetes = new AccesoADatosCadetes();

        //Esto es el Constructor de la Clase

    }

    /// <summary>Lista todos los cadetes.</summary>
    [HttpGet]
    public IActionResult GetCadetes()
    {
        var cadetes = ADCadetes.GetAll();
        return Ok(cadetes);

    }

    /// <summary>Lista un solo cadete por su ID.</summary>
    [HttpGet("{id}")]
    public IActionResult GetCadete(int id)
    {
        var cadete = ADCadetes.GetById(id);
        if (cadete is null) return NotFound();
        return Ok(cadete);
    }

    /// <summary>Elimina un cadete.</summary>
    [HttpDelete("{id}")]
    public IActionResult EliminarCadete(int id)
    {
        var cadeteEliminado = ADCadetes.Delete(id);
        if (cadeteEliminado is false) return NotFound();

        return Ok(new { mensaje = "Cadete eliminado con éxito" });
    }

    /// <summary>Crea un nuevo cadete.</summary>
    [HttpPost]
    public IActionResult CrearCadete([FromBody] Cadete cadete)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var nuevoCadete = ADCadetes.AddCadete(cadete);
        return CreatedAtAction(nameof(GetCadete), new { id = nuevoCadete.Id }, nuevoCadete);
    }

    /// <summary>Modifica un cadete del listado.</summary>
    [HttpPut("{id}")]
    public IActionResult ModificarCadete(int id, [FromBody] Cadete cadete)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var cadeteModificado = ADCadetes.Update(id, cadete);
        if (cadeteModificado is false) return NotFound();

        return Ok(new { mensaje = "Cadete modificado con éxito" });
    }



}

