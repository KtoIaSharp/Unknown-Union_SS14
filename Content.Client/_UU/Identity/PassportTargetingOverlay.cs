using System;
using System.Collections.Generic;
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
using Robust.Shared.Maths;

namespace Content.Client._UU.Identity;

/// <summary>
/// Полноэкранная наводка паспортного стола: окно прячется, игрок наводит на человека и кликает.
/// </summary>
public sealed class PassportTargetingOverlay : Control
{
    private const float PickRange = 0.9f;

    private readonly IInputManager _input = IoCManager.Resolve<IInputManager>();
    private readonly IEyeManager _eye = IoCManager.Resolve<IEyeManager>();
    private readonly IEntityManager _ent = IoCManager.Resolve<IEntityManager>();
    private readonly IUserInterfaceManager _ui = IoCManager.Resolve<IUserInterfaceManager>();

    public event Action<NetEntity>? TargetPicked;
    public event Action? Cancelled;

    public PassportTargetingOverlay()
    {
        MouseFilter = MouseFilterMode.Stop;
    }

    protected override void Draw(DrawingHandleScreen handle)
    {
        base.Draw(handle);

        var cursor = Cursor();
        var accent = new Color(0.62f, 0.55f, 0.95f, 0.95f);
        var soft = new Color(1f, 1f, 1f, 0.10f);

        handle.DrawRect(new UIBox2(cursor.X - 16, cursor.Y - 1, cursor.X + 16, cursor.Y + 1), accent);
        handle.DrawRect(new UIBox2(cursor.X - 1, cursor.Y - 16, cursor.X + 1, cursor.Y + 16), accent);
        handle.DrawRect(new UIBox2(cursor.X - 5, cursor.Y - 5, cursor.X + 5, cursor.Y + 5), soft);
        handle.DrawRect(new UIBox2(cursor.X - 2, cursor.Y - 2, cursor.X + 2, cursor.Y + 2), accent);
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
        var map = _eye.PixelToMap(_input.MouseScreenPosition);
        var lookup = _ent.System<EntityLookupSystem>();

        var found = new HashSet<Entity<HumanoidProfileComponent>>();
        lookup.GetEntitiesInRange(map, PickRange, found);

        EntityUid? best = null;
        var bestDistance = float.MaxValue;

        foreach (var candidate in found)
        {
            var position = _ent.GetComponent<TransformComponent>(candidate.Owner).WorldPosition;
            var distance = (position - map.Position).LengthSquared();
            if (distance >= bestDistance)
                continue;

            bestDistance = distance;
            best = candidate.Owner;
        }

        if (best is { } target)
            TargetPicked?.Invoke(_ent.GetNetEntity(target));
    }
}
