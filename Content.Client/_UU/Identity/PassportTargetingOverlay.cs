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
    // 3x3 тайла вокруг курсора: половина стороны — 1.5 тайла.
    private const float PickRange = 1.5f;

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
        var frame = new Color(0.62f, 0.55f, 0.95f, 0.55f);

        // Рамка зоны захвата: 3 на 3 тайла вокруг курсора.
        var half = TileHalfExtent();
        handle.DrawRect(new UIBox2(cursor.X - half, cursor.Y - half, cursor.X + half, cursor.Y + half), soft);
        handle.DrawRect(new UIBox2(cursor.X - half, cursor.Y - half, cursor.X + half, cursor.Y - half + 1), frame);
        handle.DrawRect(new UIBox2(cursor.X - half, cursor.Y + half - 1, cursor.X + half, cursor.Y + half), frame);
        handle.DrawRect(new UIBox2(cursor.X - half, cursor.Y - half, cursor.X - half + 1, cursor.Y + half), frame);
        handle.DrawRect(new UIBox2(cursor.X + half - 1, cursor.Y - half, cursor.X + half, cursor.Y + half), frame);

        handle.DrawRect(new UIBox2(cursor.X - 16, cursor.Y - 1, cursor.X + 16, cursor.Y + 1), accent);
        handle.DrawRect(new UIBox2(cursor.X - 1, cursor.Y - 16, cursor.X + 1, cursor.Y + 16), accent);
        handle.DrawRect(new UIBox2(cursor.X - 5, cursor.Y - 5, cursor.X + 5, cursor.Y + 5), soft);
        handle.DrawRect(new UIBox2(cursor.X - 2, cursor.Y - 2, cursor.X + 2, cursor.Y + 2), accent);
    }

    /// <summary>Половина стороны зоны захвата в UI-пикселях (1.5 тайла).</summary>
    private float TileHalfExtent()
    {
        var screen = _input.MouseScreenPosition;
        var map = _eye.PixelToMap(screen);
        // Пересчёт тайла в пиксели возможен только в той же карте, где стоит глаз:
        // иначе EyeManager ругается «eye on another map» и возвращает мусор.
        var eyeMap = _eye.CurrentEye.Position.MapId;
        if (map.MapId != eyeMap)
            return 48f;

        var origin = _ui.ScreenToUIPosition(screen).Position;
        var next = _ui.ScreenToUIPosition(_eye.MapToScreen(map.Offset(new Vector2(1f, 0f)))).Position;
        var tile = (next - origin).Length();
        return MathF.Max(8f, tile * 1.5f);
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
