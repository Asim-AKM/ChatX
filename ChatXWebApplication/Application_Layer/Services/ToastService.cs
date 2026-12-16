

namespace ChatXWebApp.Services;

public enum ToastType { Success, Error, Info }

public sealed record ToastMessage(Guid Id, string Text, ToastType Type);

public sealed class ToastService
{
    public event Action? OnChange;
    public List<ToastMessage> Items { get; } = new();

    public void Success(string text) => Add(text, ToastType.Success);
    public void Error(string text) => Add(text, ToastType.Error);
    public void Info(string text) => Add(text, ToastType.Info);

    private void Add(string text, ToastType type)
    {
        var toast = new ToastMessage(Guid.NewGuid(), text, type);
        Items.Add(toast);
        OnChange?.Invoke();

        // 4 second baad khud hat jaye
        _ = Task.Delay(4000).ContinueWith(_ => Remove(toast.Id));
    }

    public void Remove(Guid id)
    {
        Items.RemoveAll(t => t.Id == id);
        OnChange?.Invoke();
    }
}