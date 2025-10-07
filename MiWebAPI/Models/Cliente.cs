

namespace MiWebAPI.ModelsCliente

{
    ///<summary>
    ///Representa a un Cliente con su Nombre, Direccion, Telefono y Datos de Referrencia a la Direccion
    ///</summary>
    public class Cliente
    {


        private int id;
        private string? nombre; // Agrego el ? para  aceptar valores nulos para que no me de la Advertencia 
        private string? direccion;
        private string? telefono;
        private string? datosReferenciaDireccion;
        private List<Cliente> listadoClientes;

        ///<summary> Constructor vacío (necesario para deserialización JSON). </summary>
        public Cliente() { }
        ///<summary> Contructor de la Clase cliente con parametros </summary>
        public Cliente(int id, string nombre, string direccion, string telefono, string datosReferenciaDireccion) // parametros del constructor
        {
            this.Id = id;
            this.Nombre = nombre; //'this.nombre' se refiere al campo de la clase - sin el this. se refiere al parametro del constructor
            this.Direccion = direccion;
            this.Telefono = telefono;
            this.DatosReferenciaDireccion = datosReferenciaDireccion;
            this.listadoClientes = new List<Cliente>();

        }


        ///<summary> Identificador unico de los Clientes. </summary>
        public int Id { get; set; }
        ///<summary> Nombre del cliente. </summary>
        public string? Nombre { get => nombre; set => nombre = value; }
        ///<summary> Direccion del cliente. </summary>
        public string? Direccion { get => direccion; set => direccion = value; }
        ///<summary> Telefono del cliente. </summary>
        public string? Telefono { get => telefono; set => telefono = value; }
        ///<summary> Datos de referencia de la Direccion del cliente.</summary>
        public string? DatosReferenciaDireccion { get => datosReferenciaDireccion; set => datosReferenciaDireccion = value; }

        ///<summary> Listado de Pedidos de la cadeteria.</summary>
        public List<Cliente> ListadoClientes { get; set; } = new();

        ///<summary> Listado de Pedidos de la cadeteria.</summary>
        public void AgregarListaCliente(List<Cliente> clientes)
        {
            ListadoClientes = clientes ?? new List<Cliente>();
        }


    }
}
