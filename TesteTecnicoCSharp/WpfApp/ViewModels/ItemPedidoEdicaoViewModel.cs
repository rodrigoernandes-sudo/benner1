using WpfApp.Models;

namespace WpfApp.ViewModels
{
    public class ItemPedidoEdicaoViewModel
    {
        public ItemPedidoEdicaoViewModel(Produto produto, int quantidade)
        {
            ProdutoId = produto.Id;
            CodigoProduto = produto.Codigo;
            NomeProduto = produto.Nome;
            ValorUnitario = produto.Valor;
            Quantidade = quantidade;
        }

        public int ProdutoId { get; private set; }
        public string CodigoProduto { get; private set; }
        public string NomeProduto { get; private set; }
        public decimal ValorUnitario { get; private set; }
        public int Quantidade { get; set; }
        public decimal Subtotal { get { return ValorUnitario * Quantidade; } }

        public ItemPedido ToModel()
        {
            return new ItemPedido
            {
                ProdutoId = ProdutoId,
                CodigoProduto = CodigoProduto,
                NomeProduto = NomeProduto,
                ValorUnitario = ValorUnitario,
                Quantidade = Quantidade,
                Subtotal = Subtotal
            };
        }
    }
}
