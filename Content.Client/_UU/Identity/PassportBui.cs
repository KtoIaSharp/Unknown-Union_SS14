using Content.Shared._UU.Identity;
using Robust.Client.UserInterface;
using Robust.Shared.GameObjects;
using Robust.Shared.IoC;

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

/// <summary>Окно паспортного стола: слоты бланка и фото, выбор человека, заверение.</summary>
public sealed class PassportDeskBui : BoundUserInterface
{
    private PassportDeskWindow? _window;
    private PassportTargetingOverlay? _overlay;

    public PassportDeskBui(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
    }

    protected override void Open()
    {
        base.Open();
        _window = this.CreateWindow<PassportDeskWindow>();
        _window.OnIssueRequested += () => SendMessage(new PassportDeskIssueMessage());
        _window.OnTargetRequested += BeginTargeting;
        _window.OnClose += Close;
        _window.OpenCentered();
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);
        if (state is PassportDeskBuiState deskState)
            _window?.UpdateState(deskState);
    }

    private void BeginTargeting()
    {
        if (_window == null || _overlay != null)
            return;

        _window.Visible = false;

        _overlay = new PassportTargetingOverlay(IoCManager.Resolve<IEntityManager>().GetNetEntity(Owner));
        _overlay.TargetPicked += net =>
        {
            SendMessage(new PassportDeskTargetMessage(net));
            EndTargeting();
        };
        _overlay.Cancelled += EndTargeting;

        var root = IoCManager.Resolve<IUserInterfaceManager>().RootControl;
        root.AddChild(_overlay);
        _overlay.SetSize = root.Size;
    }

    private void EndTargeting()
    {
        _overlay?.Orphan();
        _overlay = null;

        if (_window == null)
            return;

        _window.Visible = true;
        _window.MoveToFront();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _overlay?.Orphan();
        _overlay = null;
        _window?.Dispose();
        _window = null;
    }
}
