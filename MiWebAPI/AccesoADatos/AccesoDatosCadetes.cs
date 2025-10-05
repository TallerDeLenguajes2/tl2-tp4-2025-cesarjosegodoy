using MiWebAPI.ModeloCadete;
using System.Text.Json;


namespace MiWebAPI.AcDatosCadete
{
    ///<summary>
    ///Representa el Acceso a Datos de los Cadetes
    ///</summary>
    public class AccesoADatosCadetes
    {
        private const string FilePath = "data/Cadetes.json";

        private static readonly object _lock = new();

        private List<Cadete> LeerDatos() // lee el archivo
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new List<Cadete>();

                var json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<List<Cadete>>(json) ?? new List<Cadete>(); // retorna el Listado de Estudiantes, si no encuentra nos devuelve una lista vacia con new
            }
            // si existe un error de lectura o escritura
            catch (Exception ex)
            {
                Console.WriteLine($"Error de lectura al leer los datos: {ex.Message}");
                return new List<Cadete>();
            }


        }
        private void GuardarCadetes(List<Cadete> Cadetes)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(Cadetes, options); // serealiza lo que llega
            File.WriteAllText(FilePath, json); // lo guarda como texto
        }


        /// <summary>Lista todos los cadetes.</summary>
        public List<Cadete> GetAll() // permite obtener todos los cadetes
        {   // esta parte se llama semaforos
            lock (_lock) // lock hace que solo ingrese una persona a la vez
            {
                return LeerDatos();
            }


        }

        /// <summary>Lista un solo cadete por su ID.</summary>
        public Cadete? GetById(int id)
        {
            lock (_lock)
            {

                return LeerDatos().FirstOrDefault(e => e.Id == id);
            }


        }

        /// <summary>Elimina un cadete.</summary>
        public bool Delete(int id)
        {
            lock (_lock)
            {
                var cadetes = LeerDatos();
                var cadete = cadetes.FirstOrDefault(e => e.Id == id);
                if (cadete is null) return false;

                cadetes.Remove(cadete);
                GuardarCadetes(cadetes);
                return true;
            }
        }

      /// <summary>Crea un nuevo cadete.</summary>
        public Cadete AddCadete(Cadete cadete)
        {
            lock (_lock)
            {
                var cadetes = LeerDatos();
                cadete.Id = cadetes.Any() ? cadetes.Max(e => e.Id) + 1 : 1; //pedido.Any() ? pregunto me devuelve un bool si existe me retorna un id y sino el 1 que sera el primer estudiante que creo
                cadetes.Add(cadete);// agrego el estudiante
                GuardarCadetes(cadetes);
                return cadete;
            }

        }

      /// <summary>Modifica un cadete del listado.</summary>
        public bool Update(int id, Cadete cadete)
        {
            lock (_lock)
            {
                var cadetes = LeerDatos();
                var existente = cadetes.FirstOrDefault(e => e.Id == id);
                if (existente is null) return false;

                existente.Nombre = cadete.Nombre;
                existente.Direccion = cadete.Direccion;
                existente.Telefono = cadete.Telefono;
                GuardarCadetes(cadetes);
                return true;
            }
        }
    }
}
