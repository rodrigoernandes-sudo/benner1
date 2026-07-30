using System.Runtime.Serialization;

namespace WpfApp.Models
{
    [DataContract]
    public enum FormaPagamento
    {
        [EnumMember]
        Dinheiro = 1,

        [EnumMember]
        Cartao = 2,

        [EnumMember]
        Boleto = 3
    }
}
