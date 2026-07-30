using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace WpfApp.Models
{
    [DataContract]
    public class Pedido
    {
        public Pedido()
        {
            Itens = new List<ItemPedido>();
        }

        [DataMember(Order = 1)]
        public int Id { get; set; }

        [DataMember(Order = 2)]
        public int PessoaId { get; set; }

        [DataMember(Order = 3)]
        public List<ItemPedido> Itens { get; set; }

        [DataMember(Order = 4)]
        public decimal ValorTotal { get; set; }

        [DataMember(Order = 5)]
        public DateTime DataVenda { get; set; }

        [DataMember(Order = 6)]
        public FormaPagamento FormaPagamento { get; set; }

        [DataMember(Order = 7)]
        public StatusPedido Status { get; set; }

        [DataMember(Order = 8)]
        public bool Finalizado { get; set; }
    }
}
