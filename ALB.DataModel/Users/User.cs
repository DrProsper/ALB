using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.Users;

/// <summary>
/// Справочник пользователей
/// </summary>
[AddINotifyPropertyChangedInterface]
[Table(DatabaseTables.Users)]
public partial class User
{
    public const int UserNameMaxLength = 50;
    public const int EmailMaxLength = 255;

    public User()
    {
        //UsersRights = new HashSet<UsersRight>();
        //UsersSigns = new HashSet<UsersSign>();
    }

    /// <summary>
    /// Идентификатор сотрудника для авторства, истории и прикладных связей.
    /// </summary>
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid UserId { get; set; }

    // Старый userid связывает перенесённого сотрудника с авторами и владельцами записей ALBASE.
    public int? UserIdOld { get; set; }

    /// <summary>
    /// Стабильный ApplicationUser.Id из отдельной базы Identity. Для исторических профилей допустимо пустое значение.
    /// </summary>
    public string? IdentityUserId { get; set; }

    /// <summary>
    /// Имя пользователя для показа в прикладной части.
    /// </summary>
    [NotEmpty, MaxStringLengh(UserNameMaxLength)]
    public string UserName { get; set; } = String.Empty;

    /// <summary>
    /// Инициалы для формирования префикса документов
    /// </summary>
    [NotEmpty, MaxStringLengh(2)]
    public string Nick { get; set; } = String.Empty;

    /// <summary>
    /// Пол для обращения (возможно не нужен)
    /// </summary>
    public bool? Male { get; set; }

    [Email, MaxStringLengh(EmailMaxLength)]
    public string EMail { get; set; } = String.Empty;

    /// <summary>
    /// Активен или уволен. 
    /// </summary>    
    public bool Active { get; set; } = true;

    /// <summary>
    /// Предпочтительная локаль интерфейса. Ширина соответствует users.culture в источнике.
    /// </summary>
    [NotEmpty, MaxStringLengh(10)]
    public string Culture { get; set; } = AppOptions.DefaultCulture;

    public ICollection<UserName> UserNames { get; set; } = new HashSet<UserName>();

    //    public virtual ICollection<UsersRight> UsersRights { get; set; }
    //    public virtual ICollection<UsersSign> UsersSigns { get; set; }
    
}
