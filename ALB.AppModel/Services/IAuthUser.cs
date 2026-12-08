using ALB.DataModel.Users;

namespace ALB.AppModel.Services;

public interface IAuthUser
{
    public User User { get; set; }

    public Task SetCultureAsync(string newculture);

}
