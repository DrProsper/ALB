namespace ALB.DataModel.Services;

public interface IUsersService
{
    /// <summary> Возвращает имя пользователя в формате Фамилия И.О. на указанном языке.<br/>
    /// Если язык не указан, то применяем язык по-умолчанию
    /// </summary>
    /// <param name="id">Id пользователя</param>
    /// <param name="lang">По-умолчанию берется выбранный язык для приложения
    /// <see cref="T:LanguageService.CurrentLanguage()"/></param>
    /// <returns></returns>
    Task<string> GetUserNameAsync(Guid id, LanguageId lang = LanguageId.None);

    /// <summary>
    /// Возвращает объект User. Если не найден, то вернет Null
    /// </summary>
    /// <param name="id">Код пользователя</param>
    /// <param name="withNames">Признак включения имени пользователя на всех языках</param>
    /// <returns></returns>
    Task<User?> GetUserAsync(Guid id, bool withNames = false);

    /// <summary>Находит сотрудника по стабильному ApplicationUser.Id, который сохраняется при смене имени входа.</summary>
    Task<User?> GetUserByIdentityIdAsync(string identityUserId, CancellationToken cancellationToken = default);

    /// <summary>Восстанавливает связь профиля, созданного прежним Admin с общим идентификатором.</summary>
    Task<User?> LinkLegacyIdentityProfileAsync(string identityUserId, CancellationToken cancellationToken = default);

    /// <summary>Связывает подтверждённый аккаунт с профилем. Повторный вызов возвращает тот же профиль.</summary>
    Task<User> EnsureIdentityProfileAsync(string identityUserId, string userName, string? email,
        CancellationToken cancellationToken = default);

    //Task<List<ListItemChecked<Guid>>> ListCheckedAsync(Rights rightsId, LanguageId lang = LanguageId.None);

    /// <summary> Возвращает право пользователя на определенные действия<br/>
    /// Учитывается право суперпользователя 
    /// </summary>
    /// <param name="userId">Код пользователя</param>
    /// <param name="rightsId">Код прав доступа из перечисления <see cref="Rights"/></param>
    /// <param name="ignoreAdmin">Если ты админ, то всегда возвращается true,
    /// иногда нужно игнорировать и определять права независимо от админа.</param>
    /// <returns>Имеете право или нет</returns>

    //Task<bool> RightAsync(Guid userId, Rights rightsId, bool ignoreAdmin = false);

    Task<string> GetUserNickAsync(Guid userId);
}
