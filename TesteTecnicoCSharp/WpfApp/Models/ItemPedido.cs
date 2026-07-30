using System.Runtime.Serialization;

namespace WpfApp.Models
{
    [DataContract]
    public class ItemPedido
    {
        [DataMember(Order = 1)]
        public int ProdutoId { get; set; }

        [DataMember(Order = 2)]
        public string CodigoProduto { get; set; }

        [DataMember(Order = 3)]
        public string NomeProduto { get; set; }

        [DataMember(Order = 4)]
        public decimal ValorUnitario { get; set; }

        [DataMember(Order = 5)]
        public int Quantidade { get; set; }

        [DataMember(Order = 6)]
        public decimal Subtotal { get; set; }
    }
}
