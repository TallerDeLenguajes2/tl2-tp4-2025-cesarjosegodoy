using MiWebAPI.ModelsCliente;

using System.Text.Json;

namespace MiWebAPI.AcDatosCliente
{
    ///<summary>
    ///Representa el Acceso a Datos de los Clientes
    ///</summary>
    public class AccesoADatosCliente
    {
        private const string FilePath = "Data/Clientes.json";

        private static readonly object _lock = new();

        private List<Cliente> LeerDatos()
        {
            if (!File.Exists(FilePath))
                return new List<Cliente>();

            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<Cliente>>(json) ?? new List<Cliente>();

        }
        private void GuardarCliente(List<Cliente> clientes)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(clientes, options);
            File.WriteAllText(FilePath, json);
        }
        /// <summary>Lista todos los clientes.</summary>
        public List<Cliente> GetAll()
        {
            lock (_lock)
            {
                return LeerDatos();
            }


        }

        /// <summary>Guarda una lista completa de clientes (útil si se modifican o agregan).</summary>
        public void GuardarLista(List<Cliente> clientes)
        {
            lock (_lock)
            {
                GuardarCliente(clientes);
            }
        }

        /// <summary>Agrega un nuevo cliente al archivo.</summary>
        public Cliente AddCliente(Cliente cliente)
        {
            lock (_lock)
            {
                var clientes = LeerDatos();
                cliente.Id = clientes.Any() ? clientes.Max(c => c.Id) + 1 : 1;
                clientes.Add(cliente);
                GuardarCliente(clientes);
                return cliente;
            }
        }

        /// <summary>Obtiene un cliente por su ID.</summary>
        public Cliente? GetById(int id)
        {
            lock (_lock)
            {
                return LeerDatos().FirstOrDefault(c => c.Id == id);
            }
        }

    }
}
