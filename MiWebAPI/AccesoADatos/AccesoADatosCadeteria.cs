using MiWebAPI.ModeloCadeteria;
using System.Text.Json;


namespace MiWebAPI.AcDatosCadeteria

{
    ///<summary>
    ///Representa el Acceso a Datos de la Cadeteria
    ///</summary>
    public class AccesoADatosCadeteria
    {
        private const string FilePath = "data/Cadeteria.json";

        private static readonly object _lock = new();

        private List<Cadeteria> LeerDatos() // lee el archivo
        {
            if (!File.Exists(FilePath))
                return new List<Cadeteria>();

            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<Cadeteria>>(json) ?? new List<Cadeteria>();

        }
        private void GuardarCadeterias(List<Cadeteria> Cadeterias)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(Cadeterias, options); // serealiza lo que llega
            File.WriteAllText(FilePath, json); // lo guarda como texto
        }

        ///<summary> Lista las Cadeterias </summary>
        public List<Cadeteria> GetAll() // permite obtener todos los estudiantes
        {   // esta parte se llama semaforos
            lock (_lock) // lock hace que solo ingrese una persona a la vez
            {
                return LeerDatos();
            }

        }

        ///<summary> Lista las Cadeterias por un Id </summary>
        public Cadeteria? GetById(int id)
        {
            lock (_lock)
            {

                return LeerDatos().FirstOrDefault(e => e.Id == id);
            }

        }

        /// <summary> Lee los datos de la cadetería desde un archivo JSON. </summary>
        public Cadeteria Obtener()
        {
            lock (_lock)
            {
                if (!File.Exists(FilePath))
                {
                    // Si no existe, devuelve una cadetería vacía
                    return new Cadeteria()
                    {
                        Nombre = "Sin Nombre",
                        Telefono = "Sin Teléfono"
                    };
                }

                var json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<Cadeteria>(json)
                       ?? new Cadeteria() { Nombre = "Sin Nombre", Telefono = "Sin Teléfono" };
            }
        }


    }

}

