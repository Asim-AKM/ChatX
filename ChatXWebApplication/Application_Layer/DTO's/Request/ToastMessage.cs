using Core_Layer.Enums;

namespace Application_Layer.DTO_s.Request
{
    public sealed record ToastMessage(Guid Id, string Text, ToastType Type);
}
