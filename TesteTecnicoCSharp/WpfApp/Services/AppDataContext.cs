using System.Collections.ObjectModel;
using System.Linq;
using WpfApp.Models;

namespace WpfApp.Services
{
    public class AppDataContext
    {
        private readonly JsonDataService _dataService;

        public AppDataContext(JsonDataService dataService)
        {
            _dataService = dataService;
            DataStore store = _dataService.Load();

            Pessoas = new ObservableCollection<Pessoa>(store.Pessoas.OrderBy(p => p.Nome));
            Produtos = new ObservableCollection<Produto>(store.Produtos.OrderBy(p => p.Nome));
            Pedidos = new ObservableCollection<Pedido>(store.Pedidos.OrderByDescending(p => p.DataVenda));
        }

        public ObservableCollection<Pessoa> Pessoas { get; private set; }
        public ObservableCollection<Produto> Produtos { get; private set; }
        public ObservableCollection<Pedido> Pedidos { get; private set; }

        public int NextPessoaId()
        {
            return Pessoas.Select(p => p.Id).DefaultIfEmpty(0).Max() + 1;
        }

        public int NextProdutoId()
        {
            return Produtos.Select(p => p.Id).DefaultIfEmpty(0).Max() + 1;
        }

        public int NextPedidoId()
        {
            return Pedidos.Select(p => p.Id).DefaultIfEmpty(0).Max() + 1;
        }

        public void Save()
        {
            DataStore store = new DataStore
            {
                Pessoas = Pessoas.OrderBy(p => p.Id).ToList(),
                Produtos = Produtos.OrderBy(p => p.Id).ToList(),
                Pedidos = Pedidos.OrderBy(p => p.Id).ToList()
            };

            _dataService.Save(store);
        }
    }
}
