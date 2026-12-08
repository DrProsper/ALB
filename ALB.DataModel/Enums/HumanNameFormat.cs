namespace ALB.DataModel.Enums;

public enum HumanNameFormat
{
    LastName, // Иванов
    LastNameF, // Иванов И.
    LastNameFirstName, // Иванов Иван.
    LastNameFm, // Иванов И.И.
    LastNameFirstNameMiddleName, // Иванов Иван Иванович
    FirstNameMiddleNameLastName, // Иван Иванович Иванов
}
