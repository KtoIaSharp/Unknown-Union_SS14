using Content.Shared._UU.Employment;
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

/// <summary>Станок бланков: печатает пустой паспорт и пустое удостоверение.</summary>
[RegisterComponent]
public sealed partial class DocumentPressComponent : Component;

/// <summary>Паспортный стол: заполняет бланк паспорта.</summary>
[RegisterComponent]
public sealed partial class PassportDeskComponent : Component;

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
    public readonly string Name;
    public readonly string Species;
    public readonly int Age;
    public readonly string? Citizenship;
    public readonly bool HasFaction;

    public PassportDeskBuiState(string name, string species, int age, string? citizenship, bool hasFaction)
    {
        Name = name;
        Species = species;
        Age = age;
        Citizenship = citizenship;
        HasFaction = hasFaction;
    }
}

[Serializable, NetSerializable]
public sealed class PassportDeskIssueMessage : BoundUserInterfaceMessage;
