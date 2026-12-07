using Content.Shared._UU.Identity;
using Robust.Client.UserInterface;

namespace Content.Client._UU.Identity;

/// <summary>Консоль паспортного реестра: список паспортов и аннулирование.</summary>
public sealed class PassportRegistryBui : BoundUserInterface
{
    private PassportRegistryWindow? _window;

    public PassportRegistryBui(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
    }

    protected override void Open()
    {
        base.Open();
        _window = this.CreateWindow<PassportRegistryWindow>();
        _window.OnVoidRequested += (id, @void) => SendMessage(new PassportRegistryVoidMessage(id, @void));
        _window.OnClose += Close;
        _window.OpenCentered();
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);
        if (state is PassportRegistryBuiState registryState)
            _window?.UpdateState(registryState);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _window?.Dispose();
        _window = null;
    }
}
