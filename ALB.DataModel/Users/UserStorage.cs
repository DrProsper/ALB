using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.Users;

/// <summary>
/// Хранилище пользовательких данных.<br/>
/// Предназначено для хранения несохраненных в базу данных.<br/>
/// Так же можно хранить настройки пользователей приложения (палитру, шрифты и прочее)
/// </summary>
[Table(DatabaseTables.UserStorages)]
[PrimaryKey(nameof(User.UserId), nameof(Key))]
public partial class UserStorage
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid StorageId { get; set; }

    /// <summary>
    /// Код пользователя.<br/>
    /// Работает вместе с <see cref="UserId"/> при поиске данных.<br/>
    /// Входит в состав индекса <see cref="UserId"/>,<see cref="Key"/>.
    /// </summary>
    [NotEmpty]
    public Guid UserId { get; set; } = Guid.Empty;

    /// <summary>
    /// Уникальный ключ для поиска данных
    /// Работает вместе с <see cref="Key"/> при поиске данных.<br/>
    /// Входит в состав индекса <see cref="UserId"/>,<see cref="Key"/>.
    /// </summary>
    [NotEmpty, MaxStringLengh(50)]
    public string Key { get; set; } = String.Empty;

    /// <summary>
    /// JSON строка с любыми данными
    /// </summary>
    public string? Value { get; set; }

    /// <summary>
    /// Дата и время создания (возможно пригодится в будущем).
    /// </summary>
    [NotEmpty, DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime Created { get; set; } = DateTime.UtcNow;
}
