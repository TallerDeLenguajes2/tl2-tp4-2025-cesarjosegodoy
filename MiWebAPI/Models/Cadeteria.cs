

namespace MiWebAPI.ModeloCadeteria
{
    ///<summary>
    ///Representa a una Cadeteria con su Id, Nombre y Telefono
    ///</summary>
    public class Cadeteria
    {
        ///<summary>
        ///Identificador unico de la Cadeteria.
        ///</summary>
        public int Id { get; set; }

        ///<summary>
        ///Nombre completo de la Cadeteria.
        ///</summary>
        public string Nombre { get; set; } = string.Empty;

        ///<summary>
        ///Edad del estudiante en años.
        ///</summary>
        public string Telefono { get; set; }
    }



}