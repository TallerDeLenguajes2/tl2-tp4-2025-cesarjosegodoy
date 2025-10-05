

namespace MiWebAPI.ModelsCliente

{
    ///<summary>
    ///Representa a un Cliente con su Nombre, Direccion, Telefono y Datos de Referrencia a la Direccion
    ///</summary>
    public class Cliente
    {

        private string nombre;
        private string direccion;
        private string telefono;
        private string datosReferenciaDireccion;


        ///<summary>
        ///Nombre del cliente.
        ///</summary>
        public string Nombre { get => nombre; set => nombre = value; } // Campos de la clase Publicos
        ///<summary>
        ///Direccion del cliente.
        ///</summary>
        public string Direccion { get => direccion; set => direccion = value; }
        ///<summary>
        ///Telefono del cliente.
        ///</summary>
        public string Telefono { get => telefono; set => telefono = value; }
        ///<summary>
        ///Datos de referencia de la Direccion del cliente.
        ///</summary>
        public string DatosReferenciaDireccion { get => datosReferenciaDireccion; set => datosReferenciaDireccion = value; }

    }
}
