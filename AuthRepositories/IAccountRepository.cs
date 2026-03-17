public interface IAccountRepository
{
    List<User> GetAllUsers();
    void Register(User user);

    User Login(string username, string password);


}