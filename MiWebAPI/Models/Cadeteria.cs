using MiWebAPI.ModeloCadete;
using MiWebAPI.ModelsPedidos;
using MiWebAPI.ModelsCliente;

namespace MiWebAPI.ModeloCadeteria
{

    ///<summary>Representa a una Cadeteria con su Id, Nombre, Telefono, listado de Cadetes y Listado de Pedidos </summary>
    public class Cadeteria
    {

        private int id;
        private string? nombre;
        private string? telefono;
        private List<Cadete> listadoCadetes;

        private List<Pedido> listadoPedidos;

        private List<Cliente> listadoClientes;


        ///<summary> Contructor de la Clase Cadeteria. </summary>
        public Cadeteria(int id, string nombre, string telefono)
        {
            Id = id;
            Nombre = nombre;
            Telefono = telefono;
            this.listadoCadetes = new List<Cadete>();
            this.listadoPedidos = new List<Pedido>();
            this.listadoClientes = new List<Cliente>();

        }

        ///<summary> Contructor de la Clase Cadeteria por defecto. </summary>
        public Cadeteria() { }

        ///<summary> Identificador unico de la Cadeteria. </summary>
        public int Id { get; set; }

        ///<summary> Nombre completo de la Cadeteria. </summary>
        public string Nombre { get; set; } = string.Empty;

        ///<summary> Telefono de la cadeteria.</summary>
        public string Telefono { get; set; } = string.Empty;

        ///<summary> Listado de cadetes de la cadeteria.</summary>
        public List<Cadete> ListadoCadetes { get; set; } = new();

        ///<summary> Listado de Pedidos de la cadeteria.</summary>
        public List<Pedido> ListadoPedidos { get; set; } = new();

          ///<summary> Listado de Pedidos de la cadeteria.</summary>
        public List<Cliente> ListadoClientes { get; set; } = new();

        ///<summary> Agregar Cadetes al listado de la cadeteria.</summary>
        public void AgregarListaCadetes(List<Cadete> cadetes)
        {
            ListadoCadetes = cadetes ?? new List<Cadete>();
        }

        ///<summary> Agregar Pedidos al listado de la cadeteria.</summary>
        public void AgregarListaPedidos(List<Pedido> pedidos)
        {
            ListadoPedidos = pedidos ?? new List<Pedido>();
        }
        ///<summary> Agregar Cliente al listado de la cadeteria.</summary>
        public void AgregarListaCliente(List<Cliente> cliente)
        {
            ListadoClientes = cliente ?? new List<Cliente>();
        }

    }



}