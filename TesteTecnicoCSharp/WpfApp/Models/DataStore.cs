using System.Collections.Generic;
using System.Runtime.Serialization;

namespace WpfApp.Models
{
    [DataContract]
    public class DataStore
    {
        public DataStore()
        {
            Pessoas = new List<Pessoa>();
            Produtos = new List<Produto>();
            Pedidos = new List<Pedido>();
        }

        [DataMember(Order = 1)]
        public List<Pessoa> Pessoas { get; set; }

        [DataMember(Order = 2)]
        public List<Produto> Produtos { get; set; }

        [DataMember(Order = 3)]
        public List<Pedido> Pedidos { get; set; }
    }
}
