using System;
using System.IO;
using WpfApp.Models;
using WpfApp.Services;

namespace WpfApp.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private int _selectedTabIndex;

        public MainViewModel()
        {
            string dataFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "dados.json");
            INotificationService notificationService = new MessageBoxNotificationService();
            AppDataContext context = new AppDataContext(new JsonDataService(dataFile));

            Pedidos = new PedidosViewModel(context, notificationService, OnOrderFinalized);
            Pessoas = new PessoasViewModel(context, notificationService, StartOrderForPerson);
            Produtos = new ProdutosViewModel(context, notificationService);
        }

        public PessoasViewModel Pessoas { get; private set; }
        public ProdutosViewModel Produtos { get; private set; }
        public PedidosViewModel Pedidos { get; private set; }

        public int SelectedTabIndex
        {
            get { return _selectedTabIndex; }
            set
            {
                if (_selectedTabIndex == 2 && value != 2)
                {
                    Pedidos.DiscardDraft();
                }

                SetProperty(ref _selectedTabIndex, value);
            }
        }

        private void StartOrderForPerson(Pessoa pessoa)
        {
            Pedidos.BeginNewForPerson(pessoa);
            SelectedTabIndex = 2;
        }

        private void OnOrderFinalized(int pessoaId)
        {
            Pessoas.RefreshPessoas();
            Pessoas.RefreshPedidos();
        }
    }
}
