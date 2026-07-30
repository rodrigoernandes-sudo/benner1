using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using WpfApp.Models;
using WpfApp.Services;

namespace WpfApp.ViewModels
{
    public class ProdutosViewModel : BaseViewModel
    {
        private readonly AppDataContext _context;
        private readonly INotificationService _notificationService;
        private Produto _selectedProduto;
        private Produto _editingProduto;
        private string _filtroNome;
        private string _filtroCodigo;
        private string _filtroValorInicial;
        private string _filtroValorFinal;
        private string _nomeEdicao;
        private string _codigoEdicao;
        private string _valorEdicao;
        private bool _emEdicao;

        public ProdutosViewModel(AppDataContext context, INotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;

            ProdutosFiltrados = new ObservableCollection<Produto>();

            IncluirCommand = new RelayCommand(p => Incluir());
            EditarCommand = new RelayCommand(p => Editar(), p => SelectedProduto != null);
            SalvarCommand = new RelayCommand(p => Salvar(), p => EmEdicao);
            ExcluirCommand = new RelayCommand(p => Excluir(), p => SelectedProduto != null);

            RefreshProdutos();
        }

        public ObservableCollection<Produto> ProdutosFiltrados { get; private set; }

        public ICommand IncluirCommand { get; private set; }
        public ICommand EditarCommand { get; private set; }
        public ICommand SalvarCommand { get; private set; }
        public ICommand ExcluirCommand { get; private set; }

        public string FiltroNome
        {
            get { return _filtroNome; }
            set
            {
                if (SetProperty(ref _filtroNome, value))
                {
                    RefreshProdutos();
                }
            }
        }

        public string FiltroCodigo
        {
            get { return _filtroCodigo; }
            set
            {
                if (SetProperty(ref _filtroCodigo, value))
                {
                    RefreshProdutos();
                }
            }
        }

        public string FiltroValorInicial
        {
            get { return _filtroValorInicial; }
            set
            {
                if (SetProperty(ref _filtroValorInicial, value))
                {
                    RefreshProdutos();
                }
            }
        }

        public string FiltroValorFinal
        {
            get { return _filtroValorFinal; }
            set
            {
                if (SetProperty(ref _filtroValorFinal, value))
                {
                    RefreshProdutos();
                }
            }
        }

        public Produto SelectedProduto
        {
            get { return _selectedProduto; }
            set { SetProperty(ref _selectedProduto, value); }
        }

        public int IdEdicao
        {
            get { return _editingProduto == null ? _context.NextProdutoId() : _editingProduto.Id; }
        }

        public string NomeEdicao
        {
            get { return _nomeEdicao; }
            set { SetProperty(ref _nomeEdicao, value); }
        }

        public string CodigoEdicao
        {
            get { return _codigoEdicao; }
            set { SetProperty(ref _codigoEdicao, value); }
        }

        public string ValorEdicao
        {
            get { return _valorEdicao; }
            set { SetProperty(ref _valorEdicao, value); }
        }

        public bool EmEdicao
        {
            get { return _emEdicao; }
            set { SetProperty(ref _emEdicao, value); }
        }

        public void RefreshProdutos()
        {
            int selectedId = SelectedProduto == null ? 0 : SelectedProduto.Id;
            string nome = string.IsNullOrWhiteSpace(FiltroNome) ? string.Empty : FiltroNome.Trim();
            string codigo = string.IsNullOrWhiteSpace(FiltroCodigo) ? string.Empty : FiltroCodigo.Trim();

            decimal valorInicial;
            decimal valorFinal;
            bool possuiValorInicial = TryParseDecimal(FiltroValorInicial, out valorInicial);
            bool possuiValorFinal = TryParseDecimal(FiltroValorFinal, out valorFinal);

            var resultado = _context.Produtos
                .Where(p => string.IsNullOrEmpty(nome) ||
                            (p.Nome ?? string.Empty).IndexOf(nome, StringComparison.CurrentCultureIgnoreCase) >= 0)
                .Where(p => string.IsNullOrEmpty(codigo) ||
                            (p.Codigo ?? string.Empty).IndexOf(codigo, StringComparison.CurrentCultureIgnoreCase) >= 0)
                .Where(p => !possuiValorInicial || p.Valor >= valorInicial)
                .Where(p => !possuiValorFinal || p.Valor <= valorFinal)
                .OrderBy(p => p.Nome)
                .ToList();

            ProdutosFiltrados.Clear();
            foreach (Produto produto in resultado)
            {
                ProdutosFiltrados.Add(produto);
            }

            SelectedProduto = ProdutosFiltrados.FirstOrDefault(p => p.Id == selectedId);
        }

        private void Incluir()
        {
            _editingProduto = null;
            NomeEdicao = string.Empty;
            CodigoEdicao = string.Empty;
            ValorEdicao = string.Empty;
            EmEdicao = true;
            OnPropertyChanged("IdEdicao");
        }

        private void Editar()
        {
            if (SelectedProduto == null)
            {
                return;
            }

            _editingProduto = SelectedProduto;
            NomeEdicao = SelectedProduto.Nome;
            CodigoEdicao = SelectedProduto.Codigo;
            ValorEdicao = SelectedProduto.Valor.ToString("0.00", CultureInfo.CurrentCulture);
            EmEdicao = true;
            OnPropertyChanged("IdEdicao");
        }

        private void Salvar()
        {
            string nome = string.IsNullOrWhiteSpace(NomeEdicao) ? string.Empty : NomeEdicao.Trim();
            string codigo = string.IsNullOrWhiteSpace(CodigoEdicao) ? string.Empty : CodigoEdicao.Trim();
            decimal valor;

            if (string.IsNullOrWhiteSpace(nome))
            {
                _notificationService.ShowWarning("O nome do produto é obrigatório.");
                return;
            }

            if (string.IsNullOrWhiteSpace(codigo))
            {
                _notificationService.ShowWarning("O código do produto é obrigatório.");
                return;
            }

            if (!TryParseDecimal(ValorEdicao, out valor) || valor <= 0)
            {
                _notificationService.ShowWarning("Informe um valor de produto maior que zero.");
                return;
            }

            int editingId = _editingProduto == null ? 0 : _editingProduto.Id;
            bool codigoDuplicado = _context.Produtos.Any(p =>
                p.Id != editingId &&
                string.Equals(p.Codigo, codigo, StringComparison.CurrentCultureIgnoreCase));

            if (codigoDuplicado)
            {
                _notificationService.ShowWarning("Já existe um produto cadastrado com este código.");
                return;
            }

            if (_editingProduto == null)
            {
                _editingProduto = new Produto
                {
                    Id = _context.NextProdutoId()
                };
                _context.Produtos.Add(_editingProduto);
            }

            _editingProduto.Nome = nome;
            _editingProduto.Codigo = codigo;
            _editingProduto.Valor = decimal.Round(valor, 2, MidpointRounding.AwayFromZero);

            _context.Save();
            int savedId = _editingProduto.Id;
            EmEdicao = false;
            RefreshProdutos();
            SelectedProduto = ProdutosFiltrados.FirstOrDefault(p => p.Id == savedId);
            _notificationService.ShowInformation("Produto salvo com sucesso.");
        }

        private void Excluir()
        {
            if (SelectedProduto == null)
            {
                return;
            }

            bool produtoUtilizado = _context.Pedidos.Any(p =>
                p.Itens != null && p.Itens.Any(i => i.ProdutoId == SelectedProduto.Id));

            if (produtoUtilizado)
            {
                _notificationService.ShowWarning(
                    "O produto não pode ser excluído porque já foi utilizado em um pedido.");
                return;
            }

            if (!_notificationService.Confirm("Deseja excluir o produto selecionado?"))
            {
                return;
            }

            _context.Produtos.Remove(SelectedProduto);
            _context.Save();
            SelectedProduto = null;
            RefreshProdutos();
            _notificationService.ShowInformation("Produto excluído com sucesso.");
        }

        private static bool TryParseDecimal(string value, out decimal result)
        {
            result = 0m;
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            return decimal.TryParse(
                       value,
                       NumberStyles.Number,
                       CultureInfo.CurrentCulture,
                       out result) ||
                   decimal.TryParse(
                       value,
                       NumberStyles.Number,
                       CultureInfo.InvariantCulture,
                       out result);
        }
    }
}
