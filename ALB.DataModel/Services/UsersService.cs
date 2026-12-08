namespace ALB.DataModel.Services;

public class UsersService(IDbContextFactory<AlbDbContext> contextFactory) : IUsersService
{
    private UserName userNameCached = new();
    private LanguageId languageCached = LanguageId.None;

    /// <summary> Возвращает имя пользователя в формате Фамилия И.О. на указанном языке.<br/>
    /// Если язык не указан, то применяем язык по-умолчанию
    /// </summary>
    /// <param name="id">Id пользователя</param>
    /// <param name="lang">По-умолчанию берется выбранный язык для приложения
    /// <see cref="T:LanguageService.CurrentLanguage()"/></param>
    /// <returns></returns>

    public async Task<string> GetUserNameAsync(Guid id, LanguageId lang = LanguageId.None)
    {
        // Вернем кешированные данные, если совпал id и язык
        if (userNameCached.UserId == id && languageCached == lang)
        {
            return userNameCached.GetFullName(HumanNameFormat.LastNameFm);
        }

        await using var db = await contextFactory.CreateDbContextAsync();
        IQueryable<UserName> query = (from x in db.UserNames
                                      where x.UserId == id && x.LanguageId == (lang == LanguageId.None
                                          ? Languages.CurrentLanguageId()
                                          : lang)
                                      select x);

        var result = await query.FirstOrDefaultAsync();

        if (result is null)
        {
            return String.Format(MainResources._0__not_found_,"Id");
        }

        userNameCached = result;
        languageCached = result.LanguageId;
        return userNameCached.GetFullName(HumanNameFormat.LastNameFm);

    }

    /// <summary>
    /// Возвращает объект User. Если не найден, то вернет Null
    /// </summary>
    /// <param name="id">Код пользователя</param>
    /// <param name="withNames">Признак включения имени пользователя на всех языках</param>
    /// <returns></returns>
    public async Task<User?> GetUserAsync(Guid id, bool withNames = false)
    {
        await using var db = await contextFactory.CreateDbContextAsync();

        var q = db.Users.Where(x => x.UserId == id);

        if (withNames)
        {
            q = q.Include(x => x.UserNames);
        }

        return await q.FirstOrDefaultAsync();
    }

    /*public async Task<IEnumerable<ListItem<int>>> ListAsync(Rights rightsId, LanguageId lang = LanguageId.None)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var query = from u in db.Users
                    join x in db.UsersRights on u.Userid equals x.Userid
                    where x.RightsId == (int)rightsId
                    select u;

        IEnumerable<UserName> usersItems = await GetUserNamesListAsync(query, lang);

        return from x in usersItems
               select new ListItem<int>
               { Id = x.UserId, String = x.GetFullName() };
    }
*/
    /*public async Task<IEnumerable<ListItem<int>>> ListAsync(LanguageId lang = LanguageId.None)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var query = from u in db.Users
                    where u.Active == true
                    select u;
        IEnumerable<UserName> usersItems = await GetUserNamesListAsync(query, lang);

        return (from x in usersItems
                select new ListItem<int>
                { Id = x.UserId, String = x.GetFullName() });
    }
    public async Task<List<ListItemChecked<int>>> ListCheckedAsync(
        Rights rightsId, LanguageId lang = LanguageId.None)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var query = from u in db.Users
                    join x in db.UsersRights on u.Userid equals x.Userid
                    where x.RightsId == (int)rightsId
                    select u;

        IEnumerable<UserName> usersItems = await GetUserNamesListAsync(query, lang);

        return (from x in usersItems
                select new ListItemChecked<int>(x.UserId, x.GetFullName())).ToList();
    }
*/

    /// <summary> Возвращает право пользователя на определенные действия<br/>
    /// Учитывается право суперпользователя 
    /// </summary>
    /// <param name="userId">Код пользователя</param>
    /// <param name="rightsId">Код прав доступа из перечисления <see cref="Rights"/></param>
    /// <param name="ignoreAdmin">Если ты админ, то всегда возвращается true,
    /// иногда нужно игнорировать и определять права независимо от админа.</param>
    /// <returns>Имеете право или нет</returns>

    /*public async Task<bool> RightAsync(int userId, Rights rightsId, bool ignoreAdmin = false)
    {
        int right = 0;

        await using var db = await contextFactory.CreateDbContextAsync();
        if (ignoreAdmin)
        {
            right = await (from x in db.UsersRights
                           where x.Userid == userId && x.RightsId == (int)rightsId
                           select x.Id).CountAsync();
        }
        else
        {
            right = await (from x in db.UsersRights
                           where x.Userid == userId &&
                                 (x.RightsId == (int)rightsId || x.RightsId == (int)Rights.Administration)
                           select x.Id).CountAsync();
        }

        return right > 0;
    }
    
    private async Task<IEnumerable<UserName>> GetUserNamesListAsync(IQueryable<User> users, LanguageId languageId)
    {
        if (languageId == LanguageId.None) languageId = Languages.CurrentLanguageId();
        
        IEnumerable<UserName> userNames = languageId switch
        {
            LanguageId.Ukrain => await users.Select(x => new UserName()
            {
                UserId = x.Userid,
                FirstName = x.FirstName3,
                MiddleName = x.MiddleName3,
                LastName = x.LastName3
            })
                .OrderBy(x => x.LastName + x.FirstName)
                .AsNoTracking()
                .ToListAsync(),
            LanguageId.Russian => await users.Select(x => new UserName()
            {
                UserId = x.Userid,
                FirstName = x.FirstName1,
                MiddleName = x.MiddleName1,
                LastName = x.LastName1
            })
                .OrderBy(x => x.LastName + x.FirstName)
                .AsNoTracking()
                .ToListAsync(),
            _ => await users.Select(x => new UserName()
            {
                UserId = x.UserId,
                FirstName = x.FirstName,
                MiddleName = x.MiddleName,
                LastName = x.LastName
            })
                .OrderBy(x => x.LastName + x.FirstName)
                .AsNoTracking()
                .ToListAsync()
        };
        return userNames;
    }*/

    public async Task<string> GetUserNickAsync(Guid userId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var s = await (from x in db.Users
                       where x.UserId == userId
                       select x.Nick)
            .FirstOrDefaultAsync();
        return s ?? string.Empty;
    }
}
