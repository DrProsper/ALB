using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.Base;

/// <summary>
/// Абстрактный класс, предназначен для всех производных объектов.
/// Позволяет контроллировать - кто когда создавал, изменял объект,
/// а также содержит признак удаления и версию для отслеживания изменений другим пользователем.
/// </summary>
[AddINotifyPropertyChangedInterface]
public abstract partial class BaseDbObject: IHasConcurrencyToken
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    /// <summary>
    /// Кто создал объект
    /// </summary>
    [NotEmpty, JsonIgnore, DeleteBehavior(DeleteBehavior.Restrict)]
    public User Author { get; set; } = null!;
    public Guid AuthorId { get; set; }

    /// <summary>
    /// Кто последний изменил объект
    /// </summary>
    [NotEmpty, JsonIgnore, DeleteBehavior(DeleteBehavior.Restrict)]
    public User Owner { get; set; } = null!;
    public Guid OwnerId { get; set; }

    /// <summary>
    /// Время создания объекта и дата
    /// </summary>
    [NotEmpty, DefaultValue(PostgreSqlDefaults.Now)]
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Время модификации объекта и дата
    /// </summary>
    [NotEmpty, DefaultValue(PostgreSqlDefaults.Now)]
    public DateTime ModifyTime { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Признак на удаление, в дальнейшем удалять такие объекты вручную
    /// </summary>
    [NotEmpty, DefaultValue(false)]
    public bool IsDeleted { get; set; }

    /// <summary>
    /// Версия объекта для отслеживания изменений другим пользователем.
    /// </summary>
    public uint Xmin { get; set; }
}
