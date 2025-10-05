using Microsoft.AspNetCore.Mvc;
using MiWebAPI.ModeloCadeteria;
using MiWebAPI.AcDatosCadeteria;
using MiWebAPI.AcDatosCadete;


namespace MiWebAPI.Controllers;

///<summary>
///Controlador para gestionar cadeterias.
///</summary>
[ApiController]
[Route("api/{controller}")]

public class CadeteriaController : ControllerBase
{

    private AccesoADatosCadeteria ADCadeteria;

    ///<summary>
    ///Constructor Cadeteria
    ///</summary>

    public CadeteriaController()
    {
        ADCadeteria = new AccesoADatosCadeteria();


        //Esto es el Constructor de la Clase

    }

    

    /// <summary>Lista todas las cadeterias.</summary>
    [HttpGet]
    public IActionResult GetCadeterias()
    {
        var Cadeterias = ADCadeteria.GetAll();
        return Ok(Cadeterias);

    }


    ///<summary>Obtiene una Cadeteria cuyo id corresponda con el id buscado</summary>
    ///<param name="id"> Id del Cadeteria buscada</param>
    [HttpGet("{id}")]
    public IActionResult GetCadeteria(int id)
    {
        var cadeteria = ADCadeteria.GetById(id);
        if (cadeteria is null) return NotFound();
        return Ok(cadeteria);
    }


}


