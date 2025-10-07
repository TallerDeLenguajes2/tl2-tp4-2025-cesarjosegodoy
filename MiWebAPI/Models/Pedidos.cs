

namespace MiWebAPI.ModelsPedidos
{
    ///<summary>
    ///Clase Pedido 
    ///</summary>
    public class Pedido
    {
        ///<summary>
        ///Representa a un Pedido con su Id y obs.
        ///</summary>
        private int nro;
        private string? obs;
        private Estado estadopedido;
        private int idCliente;
        private int idCadete;
        private float monto;

        ///<summary>
        ///Numero Id del pedido.
        ///</summary>
        public int Nro { get => nro; set => nro = value; }

        ///<summary>
        ///Observacion del pedido.
        ///</summary>
        public string? Obs { get => obs; set => obs = value; }

        ///<summary>
        ///Estado del pedido.
        ///</summary>
        public Estado Estadopedido { get => estadopedido; set => estadopedido = value; }

        ///<summary>
        ///Id del Cliente que solicitó el pedido.
        ///</summary>
        public int IdCliente { get => idCliente; set => idCliente = value; }

        ///<summary>
        ///Id del Cadete asignado al pedido.
        ///</summary>
        public int IdCadete { get => idCadete; set => idCadete = value; }

        ///<summary>
        ///Monto total del pedido.
        ///</summary>
        public float Monto { get => monto; set => monto = value; }
    }


}


///<summary>
///Estado del pedido.
///</summary>
public enum Estado
{
    
    /// <summary>Estado 0 </summary>
    Pendiente,
    /// <summary>Estado 1 </summary>
    Asignado,
    /// <summary>Estado 2 </summary>
    Reasignado,
    /// <summary>Estado 3 </summary>
    Cancelado
}