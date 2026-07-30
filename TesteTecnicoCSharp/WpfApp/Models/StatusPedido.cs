using System.Runtime.Serialization;

namespace WpfApp.Models
{
    [DataContract]
    public enum StatusPedido
    {
        [EnumMember]
        Pendente = 1,

        [EnumMember]
        Pago = 2,

        [EnumMember]
        Enviado = 3,

        [EnumMember]
        Recebido = 4
    }
}
