using System.Windows;

namespace WpfApp.Services
{
    public class MessageBoxNotificationService : INotificationService
    {
        public void ShowInformation(string message)
        {
            MessageBox.Show(message, "Informação", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void ShowWarning(string message)
        {
            MessageBox.Show(message, "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public void ShowError(string message)
        {
            MessageBox.Show(message, "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public bool Confirm(string message)
        {
            return MessageBox.Show(
                message,
                "Confirmação",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes;
        }
    }
}
