namespace ALB.DataModel.Users;

public class HumanName
{
    public string FirstName { get; set; } = String.Empty;
    public string MiddleName { get; set; } = String.Empty;
    public string LastName { get; set; } = String.Empty;

    public string GetFullName(HumanNameFormat humanNameFormat = HumanNameFormat.LastNameF)
    {
        string lastName = string.Empty;
        if (LastName is { Length: > 0 }) lastName = LastName;

        return humanNameFormat switch
        {
            HumanNameFormat.LastName => lastName,
            HumanNameFormat.LastNameF => LastName switch
            {
                { Length: > 0 } when (FirstName is { Length: > 0 }) =>
                    $"{lastName} {FirstName[..1]}.",
                { Length: > 0 } => lastName,
                { Length: 0 } when (FirstName is { Length: > 0 }) =>
                    $"{FirstName[..1]}.",
                _ => lastName
            },
            HumanNameFormat.LastNameFirstName => LastName switch
            {
                { Length: > 0 } when (FirstName is { Length: > 0 }) =>
                    $"{lastName} {FirstName}.",
                { Length: > 0 } => lastName,
                { Length: 0 } when (FirstName is { Length: > 0 }) =>
                    $"{FirstName}.",
                _ => lastName
            },
            HumanNameFormat.LastNameFm => FirstName switch
            {
                { Length: > 0 } when (MiddleName is { Length: > 0 }) =>
                    $"{lastName} {FirstName[..1]}. {MiddleName[..1]}.",
                { Length: > 0 } => $"{lastName} {FirstName[..1]}.",
                { Length: 0 } when (MiddleName is { Length: > 0 }) =>
                    $"{lastName} {MiddleName[..1]}.",
                _ => lastName
            },
            HumanNameFormat.LastNameFirstNameMiddleName => FirstName switch
            {
                { Length: > 0 } when (MiddleName is { Length: > 0 }) =>
                    $"{lastName} {FirstName}. {MiddleName}.",
                { Length: > 0 } => $"{lastName} {FirstName}.",
                { Length: 0 } when (MiddleName is { Length: > 0 }) => $"{lastName} {MiddleName}",
                _ => lastName
            },
            HumanNameFormat.FirstNameMiddleNameLastName => FirstName switch
            {
                { Length: > 0 } when (MiddleName is { Length: > 0 }) =>
                    $"{FirstName}. {MiddleName}. {lastName}",
                { Length: > 0 } => $"{FirstName}. {lastName}",
                { Length: 0 } when (MiddleName is { Length: > 0 }) => $"{MiddleName} {lastName}",
                _ => lastName
            },

            _ => throw new ArgumentOutOfRangeException(nameof(humanNameFormat), humanNameFormat, null)
        };
    }

}
