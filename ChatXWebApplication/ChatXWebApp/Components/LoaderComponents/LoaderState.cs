namespace ChatXWebApp.Components.LoaderComponents
{
    public class LoaderState
    {
        public bool ShowLoader { get; private set; }
        public bool SyncLoader { get; private set; }
        public bool FinishingLoader { get; private set; }

        public string ShowMessage { get; private set; } = "Connecting to ChatX...";
        public string ShowSubmessage { get; private set; } = "A thoughtful, fast and secure place for your conversations.";

        public string SyncMessage { get; private set; } = "Syncing conversations...";
        public string SyncSubmessage { get; private set; } = "Real-time chat · Privacy focused · Any device";

        public string FinishMessage { get; private set; } = "Almost ready...";
        public string FinishSubmessage { get; private set; } = "Welcome back to ChatX.";

        public event Action? OnChange;

        public void ShowShowLoader(string? message = null, string? submessage = null)
        {
            ShowMessage = message ?? ShowMessage;
            ShowSubmessage = submessage ?? ShowSubmessage;
            ShowLoader = true;
            SyncLoader = false;
            FinishingLoader = false;
            Notify();
        }

        public void ShowSyncLoader(string? message = null, string? submessage = null)
        {
            SyncMessage = message ?? SyncMessage;
            SyncSubmessage = submessage ?? SyncSubmessage;
            ShowLoader = false;
            SyncLoader = true;
            FinishingLoader = false;
            Notify();
        }

        public void ShowFinishingLoader(string? message = null, string? submessage = null)
        {
            FinishMessage = message ?? FinishMessage;
            FinishSubmessage = submessage ?? FinishSubmessage;
            ShowLoader = false;
            SyncLoader = false;
            FinishingLoader = true;
            Notify();
        }

        public void HideAll()
        {
            ShowLoader = false;
            SyncLoader = false;
            FinishingLoader = false;
            Notify();
        }

        public void UpdateShow(string message, string? submessage = null)
        {
            ShowMessage = message;
            if (submessage != null) ShowSubmessage = submessage;
            Notify();
        }

        public void UpdateSync(string message, string? submessage = null)
        {
            SyncMessage = message;
            if (submessage != null) SyncSubmessage = submessage;
            Notify();
        }

        public void UpdateFinish(string message, string? submessage = null)
        {
            FinishMessage = message;
            if (submessage != null) FinishSubmessage = submessage;
            Notify();
        }

        private void Notify() => OnChange?.Invoke();
    }
}
