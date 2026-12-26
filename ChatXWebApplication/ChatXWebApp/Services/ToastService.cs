using Application_Layer.DTO_s.Request;
using Core_Layer.Enums;

namespace ChatXWebApp.Services;

public sealed class ToastService
{
    // prop
    public event Action? OnChange;
    public List<ToastMessage> Items { get; } = new();

    // reUsable functions
    public void Success(string text) => Add(text, ToastType.Success);
    public void Error(string text) => Add(text, ToastType.Error);
    public void Info(string text) => Add(text, ToastType.Info);

    // toast invoker
    private void Add(string text, ToastType type)
    {
        var toast = new ToastMessage(Guid.NewGuid(), text, type);
        Items.Add(toast);
        OnChange?.Invoke();

        // 4 second baad khud hat jaye
        _ = Task.Delay(4000).ContinueWith(_ => Remove(toast.Id));
    }
    // toast remover
    public void Remove(Guid id)
    {
        Items.RemoveAll(t => t.Id == id);
        OnChange?.Invoke();
    }
}