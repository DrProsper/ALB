
namespace ALB.DataModel.Users
{
    public class UserSettings
    {
        public bool ShowDeletedRecords { get; set; }
        public event Action? OnChange; // Событие для уведомления компонентов

        public void UpdateShowDeleted(bool showDeleted)
        {
            ShowDeletedRecords = showDeleted;
            OnChange?.Invoke();
        }
    }
}
