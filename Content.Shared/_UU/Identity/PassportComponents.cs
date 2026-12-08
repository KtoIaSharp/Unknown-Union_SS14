using Content.Shared._UU.Employment;
using Content.Shared.Containers.ItemSlots;
using Robust.Shared.GameStates;
using Robust.Shared.Serialization;

namespace Content.Shared._UU.Identity;

/// <summary>
///     Паспорт: личность, гражданство, фото и короткий ИД для поиска в реестре.
///     Пустой бланк — тот же компонент без данных.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class PassportComponent : Component
{
    [DataField, AutoNetworkedField] public string? HolderName;
    [DataField, AutoNetworkedField] public string? Species;
    [DataField, AutoNetworkedField] public int Age;
    [DataField, AutoNetworkedField] public string? Citizenship;
    [DataField, AutoNetworkedField] public int? CitizenshipId;
    [DataField, AutoNetworkedField] public string? PassportId;
    [DataField, AutoNetworkedField] public string? IssuedBy;
    [DataField, AutoNetworkedField] public string? IssuedAt;
    [DataField, AutoNetworkedField] public bool Voided;
    [DataField, AutoNetworkedField] public PhotoSnapshot? Photo;

    [ViewVariables] public bool Issued => !string.IsNullOrEmpty(PassportId);
}

/// <summary>Паспортный стол: бланк и фотография лежат на нём, человек выбирается прицелом.</summary>
[RegisterComponent]
public sealed partial class PassportDeskComponent : Component
{
    public const string PassportSlotId = "passport";
    public const string PhotoSlotId = "photo";

    [DataField] public ItemSlot PassportSlot = new();
    [DataField] public ItemSlot PhotoSlot = new();

    /// <summary>Выбранный для заполнения человек; на клиент не уходит.</summary>
    [ViewVariables] public NetEntity? Target;
}

[Serializable, NetSerializable]
public enum PassportUiKey : byte
{
    Passport,
    Desk,
}

[Serializable, NetSerializable]
public sealed class PassportBuiState : BoundUserInterfaceState
{
    public readonly bool Issued;
    public readonly bool Voided;
    public readonly string? HolderName;
    public readonly string? Species;
    public readonly int Age;
    public readonly string? Citizenship;
    public readonly string? PassportId;
    public readonly string? IssuedBy;
    public readonly string? IssuedAt;
    public readonly PhotoSnapshot? Photo;

    public PassportBuiState(bool issued, bool voided, string? holderName, string? species, int age,
        string? citizenship, string? passportId, string? issuedBy, string? issuedAt, PhotoSnapshot? photo)
    {
        Issued = issued;
        Voided = voided;
        HolderName = holderName;
        Species = species;
        Age = age;
        Citizenship = citizenship;
        PassportId = passportId;
        IssuedBy = issuedBy;
        IssuedAt = issuedAt;
        Photo = photo;
    }
}

[Serializable, NetSerializable]
public sealed class PassportDeskBuiState : BoundUserInterfaceState
{
    public readonly bool HasPassport;
    public readonly bool HasPhoto;
    public readonly bool HasFaction;
    public readonly string? FactionName;
    public readonly string? TargetName;
    public readonly string? TargetSpecies;
    public readonly int TargetAge;

    public PassportDeskBuiState(bool hasPassport, bool hasPhoto, bool hasFaction, string? factionName,
        string? targetName, string? targetSpecies, int targetAge)
    {
        HasPassport = hasPassport;
        HasPhoto = hasPhoto;
        HasFaction = hasFaction;
        FactionName = factionName;
        TargetName = targetName;
        TargetSpecies = targetSpecies;
        TargetAge = targetAge;
    }
}

[Serializable, NetSerializable]
public sealed class PassportDeskIssueMessage : BoundUserInterfaceMessage;

/// <summary>Игрок выбрал человека, на которого оформляется паспорт.</summary>
[Serializable, NetSerializable]
public sealed class PassportDeskTargetMessage(NetEntity target) : BoundUserInterfaceMessage
{
    public readonly NetEntity Target = target;
}
