namespace WpfApp.Services
{
    public interface INotificationService
    {
        void ShowInformation(string message);
        void ShowWarning(string message);
        void ShowError(string message);
        bool Confirm(string message);
    }
}
