using System;
using System.Collections.Generic;
using Robust.Shared.Serialization;

namespace Content.Shared._UU.Identity;

/// <summary>Запись паспортного реестра: то, что консоль может найти и аннулировать.</summary>
[DataDefinition, Serializable]
public sealed partial class PassportRegistryEntry
{
    [DataField] public string PassportId = string.Empty;
    [DataField] public string HolderName = string.Empty;
    [DataField] public string Species = string.Empty;
    [DataField] public int Age;
    [DataField] public string? Citizenship;
    [DataField] public int? CitizenshipId;
    [DataField] public string? IssuedBy;
    [DataField] public string? IssuedAt;
    [DataField] public bool Voided;
}

/// <summary>Консоль паспортного реестра: поиск по ИД и аннулирование.</summary>
[RegisterComponent]
public sealed partial class PassportRegistryConsoleComponent : Component;

[Serializable, NetSerializable]
public enum PassportRegistryUiKey : byte
{
    Registry,
}

[Serializable, NetSerializable]
public sealed class PassportRegistryBuiState : BoundUserInterfaceState
{
    public readonly List<PassportRegistryEntry> Entries;
    public readonly string? Faction;

    public PassportRegistryBuiState(List<PassportRegistryEntry> entries, string? faction)
    {
        Entries = entries;
        Faction = faction;
    }
}

[Serializable, NetSerializable]
public sealed class PassportRegistryVoidMessage : BoundUserInterfaceMessage
{
    public readonly string PassportId;
    public readonly bool Void;

    public PassportRegistryVoidMessage(string passportId, bool @void)
    {
        PassportId = passportId;
        Void = @void;
    }
}
