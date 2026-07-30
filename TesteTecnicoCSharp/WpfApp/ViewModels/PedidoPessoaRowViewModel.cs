using WpfApp.Models;
using WpfApp.Services;

namespace WpfApp.ViewModels
{
    public class PedidoPessoaRowViewModel
    {
        public PedidoPessoaRowViewModel(Pedido pedido)
        {
            Pedido = pedido;
        }

        public Pedido Pedido { get; private set; }
        public int Id { get { return Pedido.Id; } }
        public System.DateTime DataVenda { get { return Pedido.DataVenda; } }
        public decimal ValorTotal { get { return Pedido.ValorTotal; } }
        public string FormaPagamento { get { return DisplayTextService.FormaPagamento(Pedido.FormaPagamento); } }
        public string Status { get { return DisplayTextService.Status(Pedido.Status); } }
    }
}
