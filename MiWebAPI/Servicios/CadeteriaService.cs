using MiWebAPI.AcDatosCadeteria;
using MiWebAPI.AcDatosCadete;
using MiWebAPI.AcDatosPedidos;
using MiWebAPI.AcDatosCliente;
using MiWebAPI.ModeloCadeteria;

using MiWebAPI.ModelsPedidos;
using System.Linq;


namespace MiWebAPI.Servicios
{

    /// <summary> Servicio que coordina la lógica entre Pedidos, Cadetes y Cadetería. ADCadeteria </summary>
    public class CadeteriaServicio
    {
        //private Cadeteria cadeteria; //Cadeteria ya no es clase estática
        private readonly AccesoADatosCadeteria ADCadeteria;
        private readonly AccesoADatosCadetes ADCadetes;
        private readonly AccesoADatosPedidos ADPedidos;
        private readonly AccesoADatosCliente ADCliente;

        /// <summary> Servicio que coordina la lógica entre Pedidos, Cadetes y Cadetería. ADCadeteria </summary>
        public CadeteriaServicio()
        {
            ADCadeteria = new AccesoADatosCadeteria();
            ADCadetes = new AccesoADatosCadetes();
            ADPedidos = new AccesoADatosPedidos();
            ADCliente = new AccesoADatosCliente();
        }

        /// <summary> Carga la cadetería completa con sus listas de cadetes y pedidos. </summary>
        public Cadeteria CargarCadeteria()
        {
            var cadeteria = ADCadeteria.Obtener();
            cadeteria.AgregarListaCadetes(ADCadetes.GetAll());
            cadeteria.AgregarListaPedidos(ADPedidos.GetAll());
            cadeteria.AgregarListaCliente(ADCliente.GetAll());
            return cadeteria;
        }

        /// <summary> Asigna un pedido a un cadete.</summary>
        public bool AsignarPedido(int pedidoId, int cadeteId)
        {
            var pedidos = ADPedidos.GetAll();
            var pedido = pedidos.FirstOrDefault(p => p.Nro == pedidoId);
            if (pedido == null) return false;

            pedido.IdCadete = cadeteId;
            pedido.Estadopedido = Estado.Asignado;
            ADPedidos.GuardarLista(pedidos);
            return true;
        }

        /// <summary> Reasigna un pedido a otro cadete.</summary>
        public bool ReasignarPedido(int pedidoId, int nuevoCadeteId)
        {
            var pedidos = ADPedidos.GetAll();
            var pedido = pedidos.FirstOrDefault(p => p.Nro == pedidoId);
            if (pedido == null) return false;

            pedido.IdCadete = nuevoCadeteId;
            pedido.Estadopedido = Estado.Reasignado;
            ADPedidos.GuardarLista(pedidos);
            return true;
        }
    }
}