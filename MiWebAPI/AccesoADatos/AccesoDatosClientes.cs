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



    }
}
