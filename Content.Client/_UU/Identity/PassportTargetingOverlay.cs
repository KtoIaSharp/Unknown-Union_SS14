using System.Numerics;
using Content.Shared.Humanoid;
using Robust.Client.Graphics;
using Robust.Client.Input;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.GameObjects;
using Robust.Shared.Input;
using Robust.Shared.IoC;
using Robust.Shared.Map;
using Robust.Shared.Player;
using Robust.Shared.Utility;

namespace Content.Client._UU.Identity;

/// <summary>
/// Режим выбора человека для паспортного стола: зона 3×3 тайла вокруг стола,
/// обычный прицел под курсором, клик — выбор ближайшего к прицелу человека внутри зоны.
/// </summary>
public sealed class PassportTargetingOverlay : Control
{
    /// <summary>Половина стороны зоны выбора: 3×3 тайла вокруг стола.</summary>
    private const float ZoneHalfExtent = 1.5f;

    private readonly IInputManager _input = IoCManager.Resolve<IInputManager>();
    private readonly IEyeManager _eye = IoCManager.Resolve<IEyeManager>();
    private readonly IEntityManager _ent = IoCManager.Resolve<IEntityManager>();
    private readonly IUserInterfaceManager _ui = IoCManager.Resolve<IUserInterfaceManager>();

    private readonly NetEntity _desk;

    public event Action<NetEntity>? TargetPicked;
    public event Action? Cancelled;

    public PassportTargetingOverlay(NetEntity desk)
    {
        _desk = desk;
        MouseFilter = MouseFilterMode.Stop;
    }

    protected override void Draw(DrawingHandleScreen handle)
    {
        base.Draw(handle);

        DrawDeskZone(handle);

        // Обычный прицел под курсором.
        var cursor = Cursor();
        var accent = new Color(0.62f, 0.55f, 0.95f, 0.95f);
        var soft = new Color(1f, 1f, 1f, 0.10f);

        handle.DrawRect(new UIBox2(cursor.X - 14, cursor.Y - 1, cursor.X + 14, cursor.Y + 1), accent);
        handle.DrawRect(new UIBox2(cursor.X - 1, cursor.Y - 14, cursor.X + 1, cursor.Y + 14), accent);
        handle.DrawRect(new UIBox2(cursor.X - 2, cursor.Y - 2, cursor.X + 2, cursor.Y + 2), soft);
    }

    /// <summary>Рамка зоны выбора вокруг стола.</summary>
    private void DrawDeskZone(DrawingHandleScreen handle)
    {
        if (!TryDeskScreen(out var center, out var tilePx))
            return;

        var half = tilePx * ZoneHalfExtent;
        var zone = new UIBox2(center.X - half, center.Y - half, center.X + half, center.Y + half);

        var fill = new Color(0.62f, 0.55f, 0.95f, 0.07f);
        var edge = new Color(0.62f, 0.55f, 0.95f, 0.75f);

        handle.DrawRect(zone, fill);
        handle.DrawRect(new UIBox2(zone.Left, zone.Top, zone.Right, zone.Top + 1), edge);
        handle.DrawRect(new UIBox2(zone.Left, zone.Bottom - 1, zone.Right, zone.Bottom), edge);
        handle.DrawRect(new UIBox2(zone.Left, zone.Top, zone.Left + 1, zone.Bottom), edge);
        handle.DrawRect(new UIBox2(zone.Right - 1, zone.Top, zone.Right, zone.Bottom), edge);
    }

    /// <summary>Центр стола в UI-пикселях и размер тайла в тех же единицах.</summary>
    private bool TryDeskScreen(out Vector2 center, out float tilePx)
    {
        center = Vector2.Zero;
        tilePx = 32f;

        if (!_ent.TryGetEntity(_desk, out var deskUid) || !_ent.TryGetComponent(deskUid.Value, out TransformComponent? xform))
            return false;

        var deskPos = xform.WorldPosition;
        var eyeMap = _eye.CurrentEye.Position.MapId;
        if (xform.MapID != eyeMap)
            return false;

        var mapCoords = new MapCoordinates(deskPos, xform.MapID);
        var origin = _ui.ScreenToUIPosition(_eye.MapToScreen(mapCoords)).Position - GlobalPosition;
        var next = _ui.ScreenToUIPosition(_eye.MapToScreen(new MapCoordinates(deskPos + new Vector2(1f, 0f), xform.MapID))).Position - GlobalPosition;

        center = origin;
        tilePx = MathF.Max(8f, (next - origin).Length());
        return true;
    }

    protected override void KeyBindDown(GUIBoundKeyEventArgs args)
    {
        base.KeyBindDown(args);

        if (args.Function == EngineKeyFunctions.UIClick)
        {
            args.Handle();
            Pick();
        }
        else if (args.Function == EngineKeyFunctions.UIRightClick)
        {
            args.Handle();
            Cancelled?.Invoke();
        }
    }

    private Vector2 Cursor()
    {
        var point = _ui.ScreenToUIPosition(_input.MouseScreenPosition);
        return point.Position - GlobalPosition;
    }

    private void Pick()
    {
        if (!_ent.TryGetEntity(_desk, out var deskUid) || !_ent.TryGetComponent(deskUid.Value, out TransformComponent? deskXform))
            return;

        var cursorMap = _eye.PixelToMap(_input.MouseScreenPosition);
        var lookup = _ent.System<EntityLookupSystem>();

        var found = new HashSet<Entity<HumanoidProfileComponent>>();
        lookup.GetEntitiesInRange(new MapCoordinates(deskXform.WorldPosition, deskXform.MapID), ZoneHalfExtent, found);

        EntityUid? best = null;
        var bestDistance = float.MaxValue;

        // Из всех, кто стоит в зоне стола, берём ближайшего к прицелу.
        foreach (var candidate in found)
        {
            var position = _ent.GetComponent<TransformComponent>(candidate.Owner).WorldPosition;
            var distance = (position - cursorMap.Position).LengthSquared();
            if (distance >= bestDistance)
                continue;

            bestDistance = distance;
            best = candidate.Owner;
        }

        if (best is { } target)
            TargetPicked?.Invoke(_ent.GetNetEntity(target));
    }
}
