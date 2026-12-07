using Content.Shared._UU.Identity;
using Robust.Client.UserInterface;

namespace Content.Client._UU.Identity;

/// <summary>Окно паспорта: только просмотр.</summary>
public sealed class PassportBui : BoundUserInterface
{
    private PassportWindow? _window;

    public PassportBui(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
    }

    protected override void Open()
    {
        base.Open();
        _window = this.CreateWindow<PassportWindow>();
        _window.OnClose += Close;
        _window.OpenCentered();
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);
        if (state is PassportBuiState passportState)
            _window?.UpdateState(passportState);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _window?.Dispose();
        _window = null;
    }
}

/// <summary>Окно паспортного стола: заполнение бланка.</summary>
public sealed class PassportDeskBui : BoundUserInterface
{
    private PassportDeskWindow? _window;

    public PassportDeskBui(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
    }

    protected override void Open()
    {
        base.Open();
        _window = this.CreateWindow<PassportDeskWindow>();
        _window.OnIssueRequested += () => SendMessage(new PassportDeskIssueMessage());
        _window.OnClose += Close;
        _window.OpenCentered();
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);
        if (state is PassportDeskBuiState deskState)
            _window?.UpdateState(deskState);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _window?.Dispose();
        _window = null;
    }
}
