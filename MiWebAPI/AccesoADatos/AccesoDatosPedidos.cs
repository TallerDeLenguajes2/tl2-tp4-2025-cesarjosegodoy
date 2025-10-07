using MiWebAPI.ModelsPedidos;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace MiWebAPI.AcDatosPedidos
{
    ///<summary>
    ///Representa el Acceso a Datos de los Pedidos
    ///</summary>
    public class AccesoADatosPedidos
    {
        //private const string FilePath = "Data/Pedidos.json";
        private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "Data", "Pedidos.json"); // ruta más fiable

        private static readonly object _lock = new();

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };
        static AccesoADatosPedidos()
        {
            _jsonOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
        }

        private List<Pedido> LeerDatos()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new List<Pedido>();

                var json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<List<Pedido>>(json, _jsonOptions) ?? new List<Pedido>();
            }
            catch (Exception ex)
            {
                // Loguear para debugging (puede ser Console, ILogger, etc.)
                Console.WriteLine($"ERROR LeerDatos: {ex.Message}");
                // Evitar que la API se caiga: devolver lista vacía o re-lanzar según tu política
                return new List<Pedido>();
            }
        }

        private void GuardarPedido(List<Pedido> pedidos)
        {
            try
            {
                var dir = Path.GetDirectoryName(FilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                var json = JsonSerializer.Serialize(pedidos, _jsonOptions);
                File.WriteAllText(FilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR GuardarPedido: {ex.Message}");
                throw; // o manejar según prefieras
            }
        }

        /// <summary>Lista todos los pedidos.</summary>
        public List<Pedido> GetAll()
        {
            lock (_lock)
            {
                return LeerDatos();
            }


        }

        ///<summary>
        ///Agrega un Pedido nuevo al listado
        ///</summary>
        ///<returns>200 OK - Pedido Agregado </returns>
        public Pedido AddPedido(Pedido pedido)
        {
            lock (_lock)
            {
                var pedidos = LeerDatos();
                pedido.Nro = pedidos.Any() ? pedidos.Max(e => e.Nro) + 1 : 1; //pedido.Any() ? pregunto me devuelve un bool si existe me retorna un id y sino el 1 que sera el primer estudiante que creo

                if (pedido.Estadopedido == 0)
                    pedido.Estadopedido = Estado.Pendiente;

                pedidos.Add(pedido);// agrego el estudiante
                GuardarPedido(pedidos);
                return pedido;
            }

        }


        /// <summary>Lista un pedido por su Nro.</summary>
        public Pedido? GetById(int nro) // ? Este método puede devolver un Pedido o null.
        {
            lock (_lock)
            {

                return LeerDatos().FirstOrDefault(e => e.Nro == nro);
            }


        }

        /// <summary>
        /// Asigna un cadete a un pedido que no tenía cadete asignado.
        /// </summary>
        public bool AsignarCadete(int nroPedido, int idCadete)
        {
            lock (_lock)
            {
                var pedidos = LeerDatos();
                var pedido = pedidos.FirstOrDefault(p => p.Nro == nroPedido);
                if (pedido is null) return false;

                // Solo asignar si el pedido no tiene cadete todavía
                if (pedido.IdCadete != 0 || pedido.Estadopedido != Estado.Pendiente)
                    return false;

                pedido.IdCadete = idCadete;
                pedido.Estadopedido = Estado.Asignado;
                GuardarPedido(pedidos);
                return true;
            }
        }

        /// <summary>
        /// Cambia el cadete asignado a un pedido existente.
        /// </summary>
        public bool CambiarCadete(int nroPedido, int nuevoIdCadete)
        {
            lock (_lock)
            {
                var pedidos = LeerDatos();
                var pedido = pedidos.FirstOrDefault(p => p.Nro == nroPedido);
                if (pedido is null) return false;

                pedido.IdCadete = nuevoIdCadete;
                pedido.Estadopedido = Estado.Reasignado;
                GuardarPedido(pedidos);
                return true;
            }
        }

        /// <summary>
        /// Modifica un Pedido asignado.
        /// </summary>
        public bool UpdatePedido(int nro, Pedido pedido)
        {
            lock (_lock)
            {
                var pedidos = LeerDatos();
                var existente = pedidos.FirstOrDefault(p => p.Nro == nro);
                if (existente is null) return false;

                existente.Obs = pedido.Obs;
                existente.Estadopedido = pedido.Estadopedido;
                existente.IdCadete = pedido.IdCadete;
                existente.IdCliente = pedido.IdCliente;
                existente.Monto = pedido.Monto;

                GuardarPedido(pedidos);
                return true;
            }
        }

        /// <summary>
        /// Permite actualizar el archivo JSON cuando se reasigna o asigna un pedido
        /// </summary>
        public void GuardarLista(List<Pedido> pedidos)
        {
            lock (_lock)
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(pedidos, options);
                File.WriteAllText(FilePath, json);
            }
        }



    }
}
