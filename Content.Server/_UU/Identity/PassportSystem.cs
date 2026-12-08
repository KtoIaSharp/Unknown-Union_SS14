using System;
using System.Collections.Generic;
using System.Linq;
using Content.Server._UU.FactionSystem;
using Content.Shared._UU.Employment;
using Content.Shared._UU.Identity;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.Examine;
using Content.Shared.GameTicking;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Humanoid;
using Content.Shared.Humanoid.Prototypes;
using Content.Shared.Interaction;
using Content.Shared.Interaction.Events;
using Content.Shared.Paper;
using Content.Shared.Popups;
using Content.Shared.UserInterface;
using Content.Shared.Verbs;
using Robust.Server.GameObjects;
using Robust.Shared.Containers;
using Robust.Shared.Localization;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;
using Robust.Shared.Timing;
using Robust.Shared.Utility;

namespace Content.Server._UU.Identity;

/// <summary>Паспорт: выдача идентификатора, окно и реестр занятых идентификаторов на раунд.</summary>
public sealed class PassportSystem : EntitySystem
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int IdLength = 4;

    [Dependency] private readonly IPrototypeManager _prototype = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly UserInterfaceSystem _ui = default!;
    [Dependency] private readonly MetaDataSystem _meta = default!;

    private readonly HashSet<string> _usedIds = new();
    private readonly Dictionary<string, PassportRegistryEntry> _registry = new();

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<PassportComponent, UseInHandEvent>(OnUseInHand);
        SubscribeLocalEvent<PassportComponent, ActivateInWorldEvent>(OnActivate);
        SubscribeLocalEvent<PassportComponent, BoundUIOpenedEvent>(OnOpened);
        SubscribeLocalEvent<PassportComponent, ExaminedEvent>(OnExamined);
        SubscribeLocalEvent<RoundRestartCleanupEvent>(OnRoundRestart);
    }

    private void OnRoundRestart(RoundRestartCleanupEvent ev)
    {
        _usedIds.Clear();
        _registry.Clear();
    }

    /// <summary>Записи реестра; при заданном государстве — только паспорта этого государства.</summary>
    public List<PassportRegistryEntry> Entries(int? factionId) =>
        _registry.Values
            .Where(e => factionId == null || e.CitizenshipId == factionId)
            .OrderBy(e => e.PassportId)
            .ToList();

    /// <summary>Аннулировать или восстановить паспорт: реестр и сам предмет.</summary>
    public bool TrySetVoided(string passportId, bool voided)
    {
        if (!_registry.TryGetValue(passportId, out var entry))
            return false;

        entry.Voided = voided;

        var query = EntityQueryEnumerator<PassportComponent>();
        while (query.MoveNext(out var uid, out var passport))
        {
            if (passport.PassportId != passportId)
                continue;

            passport.Voided = voided;
            Dirty(uid, passport);
            UpdateBui((uid, passport));
        }

        return true;
    }

    public string GenerateId()
    {
        for (var attempt = 0; attempt < 1000; attempt++)
        {
            var id = new string(Enumerable.Range(0, IdLength).Select(_ => Alphabet[_random.Next(Alphabet.Length)]).ToArray());
            if (_usedIds.Add(id))
                return id;
        }

        return "0000";
    }

    public string GameDate() =>
        new DateTime(2700, 1, 1).AddDays((int)(_timing.CurTime.TotalMinutes / 20)).ToString("dd.MM.yyyy");

    public string SpeciesName(ProtoId<SpeciesPrototype> species) =>
        _prototype.TryIndex(species, out var proto) ? proto.Name : species.Id;

    public void Issue(Entity<PassportComponent> passport, EntityUid issuer, HumanoidProfileComponent profile,
        string? citizenship, int? citizenshipId)
    {
        var comp = passport.Comp;
        comp.HolderName = Name(issuer);
        comp.Species = SpeciesName(profile.Species);
        comp.Age = profile.Age;
        comp.Citizenship = citizenship;
        comp.CitizenshipId = citizenshipId;
        comp.PassportId = GenerateId();
        comp.IssuedBy = Name(issuer);
        comp.IssuedAt = GameDate();
        Dirty(passport.Owner, comp);
        _meta.SetEntityName(passport.Owner, Loc.GetString("passport-issued-name", ("id", comp.PassportId)));

        _registry[comp.PassportId] = new PassportRegistryEntry
        {
            PassportId = comp.PassportId,
            HolderName = comp.HolderName ?? string.Empty,
            Species = comp.Species ?? string.Empty,
            Age = comp.Age,
            Citizenship = comp.Citizenship,
            CitizenshipId = comp.CitizenshipId,
            IssuedBy = comp.IssuedBy,
            IssuedAt = comp.IssuedAt,
        };

        UpdateBui(passport);
    }

    public void UpdateBui(Entity<PassportComponent> passport)
    {
        var c = passport.Comp;
        _ui.SetUiState(passport.Owner, PassportUiKey.Passport, new PassportBuiState(
            c.Issued, c.Voided, c.HolderName, c.Species, c.Age, c.Citizenship, c.PassportId,
            c.IssuedBy, c.IssuedAt, c.Photo));
    }

    private void OnUseInHand(Entity<PassportComponent> ent, ref UseInHandEvent args)
    {
        if (args.Handled)
            return;

        args.Handled = true;
        Open(ent, args.User);
    }

    private void OnActivate(Entity<PassportComponent> ent, ref ActivateInWorldEvent args)
    {
        if (args.Handled || !args.Complex)
            return;

        args.Handled = true;
        Open(ent, args.User);
    }

    private void Open(Entity<PassportComponent> passport, EntityUid user)
    {
        UpdateBui(passport);
        _ui.OpenUi(passport.Owner, PassportUiKey.Passport, user);
    }

    private void OnOpened(Entity<PassportComponent> ent, ref BoundUIOpenedEvent args) => UpdateBui(ent);

    private void OnExamined(Entity<PassportComponent> ent, ref ExaminedEvent args)
    {
        var c = ent.Comp;
        if (!c.Issued)
        {
            args.PushMarkup(Loc.GetString("passport-examine-blank"));
            return;
        }

        args.PushMarkup(Loc.GetString("passport-examine-id", ("id", c.PassportId!)));
        args.PushMarkup(Loc.GetString("passport-examine-holder", ("name", FormattedMessage.EscapeText(c.HolderName ?? string.Empty))));
        if (c.Citizenship != null)
            args.PushMarkup(Loc.GetString("passport-examine-citizenship", ("state", FormattedMessage.EscapeText(c.Citizenship))));
        if (c.Voided)
            args.PushMarkup(Loc.GetString("passport-examine-voided"));
    }
}

/// <summary>Паспортный стол: бланк и фото лежат на столе, человек выбирается прицелом.</summary>
public sealed class PassportDeskSystem : EntitySystem
{
    [Dependency] private readonly UserInterfaceSystem _ui = default!;
    [Dependency] private readonly ItemSlotsSystem _itemSlots = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly PassportSystem _passports = default!;
    [Dependency] private readonly FactionBoundSystem _factionBound = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<PassportDeskComponent, ComponentInit>(OnInit);
        SubscribeLocalEvent<PassportDeskComponent, ContainerModifiedMessage>(OnContainerModified);
        SubscribeLocalEvent<PassportDeskComponent, ActivateInWorldEvent>(OnActivate);
        SubscribeLocalEvent<PassportDeskComponent, PassportDeskTargetMessage>(OnTarget);
        SubscribeLocalEvent<PassportDeskComponent, PassportDeskIssueMessage>(OnIssue);
        SubscribeLocalEvent<PassportDeskComponent, BoundUIOpenedEvent>(OnOpened);
    }

    private void OnInit(Entity<PassportDeskComponent> ent, ref ComponentInit args)
    {
        _itemSlots.AddItemSlot(ent.Owner, PassportDeskComponent.PassportSlotId, ent.Comp.PassportSlot);
        _itemSlots.AddItemSlot(ent.Owner, PassportDeskComponent.PhotoSlotId, ent.Comp.PhotoSlot);
    }

    private void OnContainerModified(Entity<PassportDeskComponent> ent, ref ContainerModifiedMessage args) => UpdateAll(ent);

    private void OnActivate(Entity<PassportDeskComponent> ent, ref ActivateInWorldEvent args)
    {
        if (args.Handled || !args.Complex)
            return;

        args.Handled = true;
        UpdateBui(ent, args.User);
        _ui.OpenUi(ent.Owner, PassportUiKey.Desk, args.User);
    }

    private void OnOpened(Entity<PassportDeskComponent> ent, ref BoundUIOpenedEvent args) => UpdateBui(ent, args.Actor);

    private void OnTarget(Entity<PassportDeskComponent> ent, ref PassportDeskTargetMessage args)
    {
        if (!TryGetBlank(ent, out _))
        {
            _popup.PopupEntity(Loc.GetString("passport-desk-needs-blank"), ent.Owner, args.Actor, PopupType.MediumCaution);
            return;
        }

        if (!TryGetEntity(args.Target, out var targetUid) || targetUid is not { } target ||
            !TryComp<HumanoidProfileComponent>(target, out _))
        {
            _popup.PopupEntity(Loc.GetString("passport-desk-bad-target"), ent.Owner, args.Actor, PopupType.MediumCaution);
            return;
        }

        // Человек должен стоять в зоне 3×3 тайла вокруг стола, а не рядом с тем, кто заполняет.
        var deskXform = Transform(ent.Owner);
        var targetXform = Transform(target);
        if (deskXform.MapID != targetXform.MapID ||
            (targetXform.WorldPosition - deskXform.WorldPosition).Length() > 1.5f)
        {
            _popup.PopupEntity(Loc.GetString("passport-desk-bad-target"), ent.Owner, args.Actor, PopupType.MediumCaution);
            return;
        }

        ent.Comp.Target = args.Target;
        _popup.PopupEntity(Loc.GetString("passport-desk-target-selected", ("name", Name(target))), ent.Owner, args.Actor);
        UpdateAll(ent);
    }

    private void OnIssue(Entity<PassportDeskComponent> ent, ref PassportDeskIssueMessage args)
    {
        if (!TryGetBlank(ent, out var blank))
        {
            _popup.PopupEntity(Loc.GetString("passport-desk-needs-blank"), ent.Owner, args.Actor, PopupType.MediumCaution);
            return;
        }

        if (ent.Comp.Target is not { } targetNet || !TryGetEntity(targetNet, out var targetUid) || targetUid is not { } target ||
            !TryComp<HumanoidProfileComponent>(target, out var profile))
        {
            _popup.PopupEntity(Loc.GetString("passport-desk-needs-target"), ent.Owner, args.Actor, PopupType.MediumCaution);
            return;
        }

        var hasFaction = _factionBound.TryGetFaction(ent, out var factionId, out var factionName);
        _passports.Issue(blank, target, profile, hasFaction ? factionName : null, hasFaction ? factionId : null);

        // Фотография лежит в слоте стола: переносим снимок в паспорт и расходуем её.
        if (_itemSlots.TryGetSlot(ent.Owner, PassportDeskComponent.PhotoSlotId, out var photoSlot) &&
            photoSlot.Item is { } photo && TryComp<WorkPhotoComponent>(photo, out var photoComp) && photoComp.Snapshot != null)
        {
            var passport = blank.Comp;
            passport.Photo = photoComp.Snapshot;
            Dirty(blank.Owner, passport);
            QueueDel(photo);
        }

        _passports.UpdateBui(blank);
        _popup.PopupEntity(Loc.GetString("passport-desk-issued", ("id", blank.Comp.PassportId ?? string.Empty)), ent.Owner, args.Actor);

        // Готовый паспорт отдаём в руки, стол остаётся пустым.
        _itemSlots.TryEjectToHands(ent.Owner, ent.Comp.PassportSlot, args.Actor);
        ent.Comp.Target = null;
        UpdateAll(ent);
    }

    private bool TryGetBlank(Entity<PassportDeskComponent> ent, out Entity<PassportComponent> blank)
    {
        blank = default;
        if (!_itemSlots.TryGetSlot(ent.Owner, PassportDeskComponent.PassportSlotId, out var slot) || slot.Item is not { } uid)
            return false;

        if (!TryComp<PassportComponent>(uid, out var passport) || passport.Issued)
            return false;

        blank = (uid, passport);
        return true;
    }

    private void UpdateAll(Entity<PassportDeskComponent> ent)
    {
        foreach (var actor in _ui.GetActors(ent.Owner, PassportUiKey.Desk))
            UpdateBui(ent, actor);
    }

    private void UpdateBui(Entity<PassportDeskComponent> desk, EntityUid user)
    {
        var hasPassport = _itemSlots.TryGetSlot(desk.Owner, PassportDeskComponent.PassportSlotId, out var passportSlot) &&
                          passportSlot.Item != null;
        var hasPhoto = _itemSlots.TryGetSlot(desk.Owner, PassportDeskComponent.PhotoSlotId, out var photoSlot) &&
                       photoSlot.Item != null;

        var hasFaction = _factionBound.TryGetFaction(desk, out _, out var factionName);

        string? targetName = null;
        string? targetSpecies = null;
        var targetAge = 0;
        if (desk.Comp.Target is { } net && TryGetEntity(net, out var targetUid) && targetUid is { } target &&
            TryComp<HumanoidProfileComponent>(target, out var profile))
        {
            targetName = Name(target);
            targetSpecies = _passports.SpeciesName(profile.Species);
            targetAge = profile.Age;
        }

        _ui.SetUiState(desk.Owner, PassportUiKey.Desk,
            new PassportDeskBuiState(hasPassport, hasPhoto, hasFaction, factionName, targetName, targetSpecies, targetAge));
    }
}

/// <summary>Passport registry console: list, search by ID and void.</summary>
public sealed class PassportRegistrySystem : EntitySystem
{
    [Dependency] private readonly UserInterfaceSystem _ui = default!;
    [Dependency] private readonly PassportSystem _passports = default!;
    [Dependency] private readonly FactionBoundSystem _factionBound = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<PassportRegistryConsoleComponent, ActivateInWorldEvent>(OnActivate);
        SubscribeLocalEvent<PassportRegistryConsoleComponent, BoundUIOpenedEvent>(OnOpened);
        SubscribeLocalEvent<PassportRegistryConsoleComponent, PassportRegistryVoidMessage>(OnVoid);
    }

    private void OnActivate(Entity<PassportRegistryConsoleComponent> ent, ref ActivateInWorldEvent args)
    {
        if (args.Handled || !args.Complex)
            return;

        args.Handled = true;
        UpdateBui(ent, args.User);
        _ui.OpenUi(ent.Owner, PassportRegistryUiKey.Registry, args.User);
    }

    private void OnOpened(Entity<PassportRegistryConsoleComponent> ent, ref BoundUIOpenedEvent args) => UpdateBui(ent, args.Actor);

    private void OnVoid(Entity<PassportRegistryConsoleComponent> ent, ref PassportRegistryVoidMessage args)
    {
        if (!_passports.TrySetVoided(args.PassportId, args.Void))
        {
            _popup.PopupEntity(Loc.GetString("passport-registry-entry-missing"), ent.Owner, args.Actor, PopupType.MediumCaution);
            return;
        }

        _popup.PopupEntity(
            Loc.GetString(args.Void ? "passport-registry-voided" : "passport-registry-restored", ("id", args.PassportId)),
            ent.Owner, args.Actor);
        UpdateBui(ent, args.Actor);
    }

    private void UpdateBui(Entity<PassportRegistryConsoleComponent> ent, EntityUid user)
    {
        int? factionId = null;
        string? factionName = null;
        if (_factionBound.TryGetFaction(ent, out var id, out var name))
        {
            factionId = id;
            factionName = name;
        }

        _ui.SetUiState(ent.Owner, PassportRegistryUiKey.Registry,
            new PassportRegistryBuiState(_passports.Entries(factionId), factionName));
    }
}
