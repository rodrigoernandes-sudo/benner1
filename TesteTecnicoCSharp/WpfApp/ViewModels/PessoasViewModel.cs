using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using WpfApp.Models;
using WpfApp.Services;

namespace WpfApp.ViewModels
{
    public class PessoasViewModel : BaseViewModel
    {
        private readonly AppDataContext _context;
        private readonly INotificationService _notificationService;
        private readonly Action<Pessoa> _startOrderAction;
        private Pessoa _selectedPessoa;
        private Pessoa _editingPessoa;
        private string _filtroNome;
        private string _filtroCpf;
        private string _nomeEdicao;
        private string _cpfEdicao;
        private string _enderecoEdicao;
        private bool _emEdicao;
        private string _filtroPedidosSelecionado;

        public PessoasViewModel(
            AppDataContext context,
            INotificationService notificationService,
            Action<Pessoa> startOrderAction)
        {
            _context = context;
            _notificationService = notificationService;
            _startOrderAction = startOrderAction;

            PessoasFiltradas = new ObservableCollection<Pessoa>();
            PedidosPessoa = new ObservableCollection<PedidoPessoaRowViewModel>();
            OpcoesFiltroPedidos = new ObservableCollection<string>
            {
                "Todos",
                "Entregues",
                "Pagos",
                "Pendentes de pagamento"
            };

            _filtroPedidosSelecionado = "Todos";

            IncluirCommand = new RelayCommand(p => Incluir());
            EditarCommand = new RelayCommand(p => Editar(), p => SelectedPessoa != null);
            SalvarCommand = new RelayCommand(p => Salvar(), p => EmEdicao);
            ExcluirCommand = new RelayCommand(p => Excluir(), p => SelectedPessoa != null);
            IncluirPedidoCommand = new RelayCommand(p => IncluirPedido(), p => SelectedPessoa != null);
            MarcarPagoCommand = new RelayCommand(MarcarPago, PodeMarcarPago);
            MarcarEnviadoCommand = new RelayCommand(MarcarEnviado, PodeMarcarEnviado);
            MarcarRecebidoCommand = new RelayCommand(MarcarRecebido, PodeMarcarRecebido);

            RefreshPessoas();
        }

        public ObservableCollection<Pessoa> PessoasFiltradas { get; private set; }
        public ObservableCollection<PedidoPessoaRowViewModel> PedidosPessoa { get; private set; }
        public ObservableCollection<string> OpcoesFiltroPedidos { get; private set; }

        public ICommand IncluirCommand { get; private set; }
        public ICommand EditarCommand { get; private set; }
        public ICommand SalvarCommand { get; private set; }
        public ICommand ExcluirCommand { get; private set; }
        public ICommand IncluirPedidoCommand { get; private set; }
        public ICommand MarcarPagoCommand { get; private set; }
        public ICommand MarcarEnviadoCommand { get; private set; }
        public ICommand MarcarRecebidoCommand { get; private set; }

        public string FiltroNome
        {
            get { return _filtroNome; }
            set
            {
                if (SetProperty(ref _filtroNome, value))
                {
                    RefreshPessoas();
                }
            }
        }

        public string FiltroCpf
        {
            get { return _filtroCpf; }
            set
            {
                if (SetProperty(ref _filtroCpf, value))
                {
                    RefreshPessoas();
                }
            }
        }

        public Pessoa SelectedPessoa
        {
            get { return _selectedPessoa; }
            set
            {
                if (SetProperty(ref _selectedPessoa, value))
                {
                    RefreshPedidos();
                }
            }
        }

        public int IdEdicao
        {
            get { return _editingPessoa == null ? _context.NextPessoaId() : _editingPessoa.Id; }
        }

        public string NomeEdicao
        {
            get { return _nomeEdicao; }
            set { SetProperty(ref _nomeEdicao, value); }
        }

        public string CpfEdicao
        {
            get { return _cpfEdicao; }
            set { SetProperty(ref _cpfEdicao, value); }
        }

        public string EnderecoEdicao
        {
            get { return _enderecoEdicao; }
            set { SetProperty(ref _enderecoEdicao, value); }
        }

        public bool EmEdicao
        {
            get { return _emEdicao; }
            set { SetProperty(ref _emEdicao, value); }
        }

        public string FiltroPedidosSelecionado
        {
            get { return _filtroPedidosSelecionado; }
            set
            {
                if (SetProperty(ref _filtroPedidosSelecionado, value))
                {
                    RefreshPedidos();
                }
            }
        }

        public void RefreshPessoas()
        {
            int selectedId = SelectedPessoa == null ? 0 : SelectedPessoa.Id;
            string nome = string.IsNullOrWhiteSpace(FiltroNome) ? string.Empty : FiltroNome.Trim();
            string cpf = CpfValidator.SomenteNumeros(FiltroCpf);

            var resultado = _context.Pessoas
                .Where(p => string.IsNullOrEmpty(nome) ||
                            (p.Nome ?? string.Empty).IndexOf(nome, StringComparison.CurrentCultureIgnoreCase) >= 0)
                .Where(p => string.IsNullOrEmpty(cpf) ||
                            CpfValidator.SomenteNumeros(p.Cpf).Contains(cpf))
                .OrderBy(p => p.Nome)
                .ToList();

            PessoasFiltradas.Clear();
            foreach (Pessoa pessoa in resultado)
            {
                PessoasFiltradas.Add(pessoa);
            }

            SelectedPessoa = PessoasFiltradas.FirstOrDefault(p => p.Id == selectedId);
        }

        public void RefreshPedidos()
        {
            PedidosPessoa.Clear();

            if (SelectedPessoa == null)
            {
                return;
            }

            var pedidos = _context.Pedidos
                .Where(p => p.PessoaId == SelectedPessoa.Id);

            switch (FiltroPedidosSelecionado)
            {
                case "Entregues":
                    pedidos = pedidos.Where(p => p.Status == StatusPedido.Recebido);
                    break;
                case "Pagos":
                    pedidos = pedidos.Where(p => p.Status != StatusPedido.Pendente);
                    break;
                case "Pendentes de pagamento":
                    pedidos = pedidos.Where(p => p.Status == StatusPedido.Pendente);
                    break;
            }

            foreach (Pedido pedido in pedidos.OrderByDescending(p => p.DataVenda))
            {
                PedidosPessoa.Add(new PedidoPessoaRowViewModel(pedido));
            }
        }

        private void Incluir()
        {
            _editingPessoa = null;
            NomeEdicao = string.Empty;
            CpfEdicao = string.Empty;
            EnderecoEdicao = string.Empty;
            EmEdicao = true;
            OnPropertyChanged("IdEdicao");
        }

        private void Editar()
        {
            if (SelectedPessoa == null)
            {
                return;
            }

            _editingPessoa = SelectedPessoa;
            NomeEdicao = SelectedPessoa.Nome;
            CpfEdicao = SelectedPessoa.Cpf;
            EnderecoEdicao = SelectedPessoa.Endereco;
            EmEdicao = true;
            OnPropertyChanged("IdEdicao");
        }

        private void Salvar()
        {
            string nome = string.IsNullOrWhiteSpace(NomeEdicao) ? string.Empty : NomeEdicao.Trim();
            string cpfNumeros = CpfValidator.SomenteNumeros(CpfEdicao);

            if (string.IsNullOrWhiteSpace(nome))
            {
                _notificationService.ShowWarning("O nome da pessoa é obrigatório.");
                return;
            }

            if (!CpfValidator.IsValid(cpfNumeros))
            {
                _notificationService.ShowWarning("Informe um CPF válido.");
                return;
            }

            int editingId = _editingPessoa == null ? 0 : _editingPessoa.Id;
            bool cpfDuplicado = _context.Pessoas.Any(p =>
                p.Id != editingId && CpfValidator.SomenteNumeros(p.Cpf) == cpfNumeros);

            if (cpfDuplicado)
            {
                _notificationService.ShowWarning("Já existe uma pessoa cadastrada com este CPF.");
                return;
            }

            if (_editingPessoa == null)
            {
                _editingPessoa = new Pessoa
                {
                    Id = _context.NextPessoaId()
                };
                _context.Pessoas.Add(_editingPessoa);
            }

            _editingPessoa.Nome = nome;
            _editingPessoa.Cpf = CpfValidator.Formatar(cpfNumeros);
            _editingPessoa.Endereco = string.IsNullOrWhiteSpace(EnderecoEdicao)
                ? string.Empty
                : EnderecoEdicao.Trim();

            _context.Save();
            int savedId = _editingPessoa.Id;
            EmEdicao = false;
            RefreshPessoas();
            SelectedPessoa = PessoasFiltradas.FirstOrDefault(p => p.Id == savedId);
            _notificationService.ShowInformation("Pessoa salva com sucesso.");
        }

        private void Excluir()
        {
            if (SelectedPessoa == null)
            {
                return;
            }

            if (_context.Pedidos.Any(p => p.PessoaId == SelectedPessoa.Id))
            {
                _notificationService.ShowWarning(
                    "A pessoa não pode ser excluída porque possui pedidos vinculados.");
                return;
            }

            if (!_notificationService.Confirm("Deseja excluir a pessoa selecionada?"))
            {
                return;
            }

            _context.Pessoas.Remove(SelectedPessoa);
            _context.Save();
            SelectedPessoa = null;
            RefreshPessoas();
            _notificationService.ShowInformation("Pessoa excluída com sucesso.");
        }

        private void IncluirPedido()
        {
            if (SelectedPessoa != null)
            {
                _startOrderAction(SelectedPessoa);
            }
        }

        private bool PodeMarcarPago(object parameter)
        {
            PedidoPessoaRowViewModel row = parameter as PedidoPessoaRowViewModel;
            return row != null && row.Pedido.Status == StatusPedido.Pendente;
        }

        private bool PodeMarcarEnviado(object parameter)
        {
            PedidoPessoaRowViewModel row = parameter as PedidoPessoaRowViewModel;
            return row != null && row.Pedido.Status == StatusPedido.Pago;
        }

        private bool PodeMarcarRecebido(object parameter)
        {
            PedidoPessoaRowViewModel row = parameter as PedidoPessoaRowViewModel;
            return row != null && row.Pedido.Status == StatusPedido.Enviado;
        }

        private void MarcarPago(object parameter)
        {
            AlterarStatus(parameter as PedidoPessoaRowViewModel, StatusPedido.Pago);
        }

        private void MarcarEnviado(object parameter)
        {
            AlterarStatus(parameter as PedidoPessoaRowViewModel, StatusPedido.Enviado);
        }

        private void MarcarRecebido(object parameter)
        {
            AlterarStatus(parameter as PedidoPessoaRowViewModel, StatusPedido.Recebido);
        }

        private void AlterarStatus(PedidoPessoaRowViewModel row, StatusPedido status)
        {
            if (row == null)
            {
                return;
            }

            row.Pedido.Status = status;
            _context.Save();
            RefreshPedidos();
        }
    }
}
