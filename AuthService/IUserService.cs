public interface IUserService
{
    UserViewModel Login(LoginRequestModel login);

    void Register(UserViewModel user);

    List<UserViewModel> GetAllUsers();
}