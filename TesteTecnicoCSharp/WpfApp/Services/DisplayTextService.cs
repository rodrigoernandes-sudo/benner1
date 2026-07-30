using WpfApp.Models;

namespace WpfApp.Services
{
    public static class DisplayTextService
    {
        public static string FormaPagamento(FormaPagamento formaPagamento)
        {
            switch (formaPagamento)
            {
                case Models.FormaPagamento.Dinheiro:
                    return "Dinheiro";
                case Models.FormaPagamento.Cartao:
                    return "Cartão";
                case Models.FormaPagamento.Boleto:
                    return "Boleto";
                default:
                    return string.Empty;
            }
        }

        public static string Status(StatusPedido status)
        {
            switch (status)
            {
                case StatusPedido.Pendente:
                    return "Pendente";
                case StatusPedido.Pago:
                    return "Pago";
                case StatusPedido.Enviado:
                    return "Enviado";
                case StatusPedido.Recebido:
                    return "Recebido";
                default:
                    return string.Empty;
            }
        }

        public static bool TryParseFormaPagamento(string texto, out FormaPagamento formaPagamento)
        {
            if (texto == "Dinheiro")
            {
                formaPagamento = Models.FormaPagamento.Dinheiro;
                return true;
            }

            if (texto == "Cartão")
            {
                formaPagamento = Models.FormaPagamento.Cartao;
                return true;
            }

            if (texto == "Boleto")
            {
                formaPagamento = Models.FormaPagamento.Boleto;
                return true;
            }

            formaPagamento = default(FormaPagamento);
            return false;
        }
    }
}
