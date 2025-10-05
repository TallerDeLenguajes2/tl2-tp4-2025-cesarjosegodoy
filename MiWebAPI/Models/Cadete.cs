

namespace MiWebAPI.ModeloCadete
{
    ///<summary>
    ///Representa a un Cadete con su Id, Nombre , Direccion, Telefono y Su lista de Pedidos
    ///</summary>
    public class Cadete
    {

        private int id;
        private string nombre;
        private string direccion;
        private string telefono;

        ///<summary>
        ///Identificador unico del Cadete.
        ///</summary>
        public int Id { get => id; set => id = value; }
        ///<summary>
        ///Nombre completo del Cadete.
        ///</summary>
        public string Nombre { get => nombre; set => nombre = value; }
        ///<summary>
        ///Direccion del Cadete.
        ///</summary>
        public string Direccion { get => direccion; set => direccion = value; }
        ///<summary>
        ///Telefono del Cadete.
        ///</summary>
        public string Telefono { get => telefono; set => telefono = value; }


    }


}