using ALB.DataModel.Users;

namespace ALB.AppModel.Services;

public interface IAuthUser
{
    Task<User?> GetUserAsync();

    Task SetCultureAsync(string culture);

}
