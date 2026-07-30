using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using WpfApp.Models;
using WpfApp.Services;

namespace WpfApp.ViewModels
{
    public class PedidosViewModel : BaseViewModel
    {
        private readonly AppDataContext _context;
        private readonly INotificationService _notificationService;
        private readonly Action<int> _orderFinalizedAction;
        private Pessoa _selectedPessoa;
        private Produto _selectedProduto;
        private string _quantidadeTexto;
        private string _formaPagamentoSelecionada;
        private bool _isDraftActive;
        private string _mensagemEstado;
        private int _pedidoIdExibido;

        public PedidosViewModel(
            AppDataContext context,
            INotificationService notificationService,
            Action<int> orderFinalizedAction)
        {
            _context = context;
            _notificationService = notificationService;
            _orderFinalizedAction = orderFinalizedAction;

            Itens = new ObservableCollection<ItemPedidoEdicaoViewModel>();
            OpcoesFormaPagamento = new ObservableCollection<string>
            {
                "Dinheiro",
                "Cartão",
                "Boleto"
            };

            NovoPedidoCommand = new RelayCommand(p => NovoPedido());
            AdicionarProdutoCommand = new RelayCommand(p => AdicionarProduto(), p => IsDraftActive);
            RemoverProdutoCommand = new RelayCommand(RemoverProduto, p => IsDraftActive && p is ItemPedidoEdicaoViewModel);
            FinalizarPedidoCommand = new RelayCommand(p => FinalizarPedido(), p => IsDraftActive);

            NovoPedido();
        }

        public ObservableCollection<Pessoa> Pessoas
        {
            get { return _context.Pessoas; }
        }

        public ObservableCollection<Produto> Produtos
        {
            get { return _context.Produtos; }
        }

        public ObservableCollection<ItemPedidoEdicaoViewModel> Itens { get; private set; }
        public ObservableCollection<string> OpcoesFormaPagamento { get; private set; }

        public ICommand NovoPedidoCommand { get; private set; }
        public ICommand AdicionarProdutoCommand { get; private set; }
        public ICommand RemoverProdutoCommand { get; private set; }
        public ICommand FinalizarPedidoCommand { get; private set; }

        public Pessoa SelectedPessoa
        {
            get { return _selectedPessoa; }
            set
            {
                if (SetProperty(ref _selectedPessoa, value))
                {
                    OnPropertyChanged("HasUnfinishedDraft");
                }
            }
        }

        public Produto SelectedProduto
        {
            get { return _selectedProduto; }
            set { SetProperty(ref _selectedProduto, value); }
        }

        public string QuantidadeTexto
        {
            get { return _quantidadeTexto; }
            set { SetProperty(ref _quantidadeTexto, value); }
        }

        public string FormaPagamentoSelecionada
        {
            get { return _formaPagamentoSelecionada; }
            set
            {
                if (SetProperty(ref _formaPagamentoSelecionada, value))
                {
                    OnPropertyChanged("HasUnfinishedDraft");
                }
            }
        }

        public bool IsDraftActive
        {
            get { return _isDraftActive; }
            private set
            {
                if (SetProperty(ref _isDraftActive, value))
                {
                    OnPropertyChanged("HasUnfinishedDraft");
                }
            }
        }

        public string MensagemEstado
        {
            get { return _mensagemEstado; }
            private set { SetProperty(ref _mensagemEstado, value); }
        }

        public int PedidoIdPrevisto
        {
            get { return _pedidoIdExibido; }
        }

        public decimal ValorTotal
        {
            get { return Itens.Sum(i => i.Subtotal); }
        }

        public bool HasUnfinishedDraft
        {
            get
            {
                return IsDraftActive &&
                       (SelectedPessoa != null ||
                        SelectedProduto != null ||
                        Itens.Count > 0 ||
                        !string.IsNullOrWhiteSpace(FormaPagamentoSelecionada));
            }
        }

        public void BeginNewForPerson(Pessoa pessoa)
        {
            NovoPedido();
            SelectedPessoa = pessoa;
        }

        public void DiscardDraft()
        {
            if (!IsDraftActive)
            {
                return;
            }

            Itens.Clear();
            SelectedPessoa = null;
            SelectedProduto = null;
            QuantidadeTexto = "1";
            FormaPagamentoSelecionada = null;
            IsDraftActive = false;
            MensagemEstado = "O pedido não finalizado foi descartado.";
            NotifyCalculatedProperties();
        }

        private void NovoPedido()
        {
            Itens.Clear();
            SelectedPessoa = null;
            SelectedProduto = null;
            QuantidadeTexto = "1";
            FormaPagamentoSelecionada = null;
            _pedidoIdExibido = _context.NextPedidoId();
            IsDraftActive = true;
            MensagemEstado = "Novo pedido em edição. O pedido só será salvo ao finalizar.";
            NotifyCalculatedProperties();
        }

        private void AdicionarProduto()
        {
            if (SelectedProduto == null)
            {
                _notificationService.ShowWarning("Selecione um produto.");
                return;
            }

            int quantidade;
            if (!int.TryParse(QuantidadeTexto, out quantidade) || quantidade <= 0)
            {
                _notificationService.ShowWarning("Informe uma quantidade inteira maior que zero.");
                return;
            }

            ItemPedidoEdicaoViewModel existente = Itens.FirstOrDefault(i => i.ProdutoId == SelectedProduto.Id);
            if (existente != null)
            {
                int novaQuantidade = existente.Quantidade + quantidade;
                int index = Itens.IndexOf(existente);
                Itens[index] = new ItemPedidoEdicaoViewModel(SelectedProduto, novaQuantidade);
            }
            else
            {
                Itens.Add(new ItemPedidoEdicaoViewModel(SelectedProduto, quantidade));
            }

            SelectedProduto = null;
            QuantidadeTexto = "1";
            NotifyCalculatedProperties();
        }

        private void RemoverProduto(object parameter)
        {
            ItemPedidoEdicaoViewModel item = parameter as ItemPedidoEdicaoViewModel;
            if (item == null)
            {
                return;
            }

            Itens.Remove(item);
            NotifyCalculatedProperties();
        }

        private void FinalizarPedido()
        {
            if (SelectedPessoa == null)
            {
                _notificationService.ShowWarning("Selecione a pessoa do pedido.");
                return;
            }

            if (Itens.Count == 0)
            {
                _notificationService.ShowWarning("Adicione pelo menos um produto ao pedido.");
                return;
            }

            FormaPagamento formaPagamento;
            if (!DisplayTextService.TryParseFormaPagamento(FormaPagamentoSelecionada, out formaPagamento))
            {
                _notificationService.ShowWarning("Selecione a forma de pagamento.");
                return;
            }

            Pedido pedido = new Pedido
            {
                Id = _pedidoIdExibido,
                PessoaId = SelectedPessoa.Id,
                Itens = Itens.Select(i => i.ToModel()).ToList(),
                ValorTotal = decimal.Round(ValorTotal, 2, MidpointRounding.AwayFromZero),
                DataVenda = DateTime.Now,
                FormaPagamento = formaPagamento,
                Status = StatusPedido.Pendente,
                Finalizado = true
            };

            _context.Pedidos.Add(pedido);
            _context.Save();

            IsDraftActive = false;
            MensagemEstado = string.Format(
                "Pedido nº {0} finalizado com status Pendente. A edição foi bloqueada.",
                pedido.Id);
            OnPropertyChanged("PedidoIdPrevisto");
            OnPropertyChanged("HasUnfinishedDraft");

            if (_orderFinalizedAction != null)
            {
                _orderFinalizedAction(pedido.PessoaId);
            }

            _notificationService.ShowInformation("Pedido finalizado e salvo com sucesso.");
        }

        private void NotifyCalculatedProperties()
        {
            OnPropertyChanged("ValorTotal");
            OnPropertyChanged("HasUnfinishedDraft");
            OnPropertyChanged("PedidoIdPrevisto");
        }
    }
}
