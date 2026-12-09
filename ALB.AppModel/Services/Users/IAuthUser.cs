using ALB.DataModel.Users;

namespace ALB.AppModel.Services.Users;

public interface IAuthUser
{
    Task<User?> GetUserAsync();

    Task SetCultureAsync(string culture);

}
