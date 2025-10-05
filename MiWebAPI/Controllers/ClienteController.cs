using Microsoft.AspNetCore.Mvc;
using MiWebAPI.AcDatosCliente;
using MiWebAPI.AcDatosCadeteria;



namespace MiWebAPI.Controllers;

///<summary>
///Controlador para gestionar clientes.
///</summary>

[ApiController]
[Route("api3/{controller}")]


public class ClienteController : ControllerBase
{

    private AccesoADatosCliente ADCliente;

    ///<summary>
    ///Constructor Cliente
    ///</summary>

    public ClienteController()
    {
        ADCliente = new AccesoADatosCliente();


        //Esto es el Constructor de la Clase

    }

 /// <summary>Lista todos los clientes.</summary>
    [HttpGet]
    public IActionResult GetCliente()
    {
        var Cadeterias = ADCliente.GetAll();
        return Ok(Cadeterias);

    }

}