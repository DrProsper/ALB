using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.Users;

/// <summary>
/// Справочник пользователей
/// </summary>
[AddINotifyPropertyChangedInterface]
[Table("Users")]
public partial class User
{
    public User()
    {
        //UsersRights = new HashSet<UsersRight>();
        //UsersSigns = new HashSet<UsersSign>();
    }

    /// <summary>
    /// Код пользователя (не совпадает с кодом пользователя Identity)
    /// Используется системой повсеместно
    /// </summary>
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid UserId { get; set; }

    [Obsolete("Delete after import from old database")]
    public int UserIdOld { get; set; }

    /// <summary>
    /// Имя пользователя должно совпадать с Identity и быть уникальным
    /// </summary>
    [NotEmpty, MaxStringLengh(50)]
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

    [Email, MaxStringLengh(255)]
    public string EMail { get; set; } = String.Empty;

    /// <summary>
    /// Активен или уволен. 
    /// </summary>    
    public bool Active { get; set; } = true;

    /// <summary>
    /// Определяет предвочтительный язык для интерфейса
    /// </summary>
    [NotEmpty, MaxStringLengh(5)]
    public string Culture { get; set; } = "en-EN";

    public ICollection<UserName> UserNames { get; set; } = new HashSet<UserName>();

    //    public virtual ICollection<UsersRight> UsersRights { get; set; }
    //    public virtual ICollection<UsersSign> UsersSigns { get; set; }
    
}
