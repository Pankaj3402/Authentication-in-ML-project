
public class AccountRepository : IAccountRepository
{
    AuthDbContext _dbContext;

    public AccountRepository(AuthDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<User> GetAllUsers()
    {
        return _dbContext.Users.ToList();
    }

    public User Login(string username, string password)
    {
        User user = null;

        user= _dbContext.Users.FirstOrDefault(u=> u.Name.Equals(username)&&
        u.Password.Equals(password));

        return user;
    }

    public void Register(User user)
    {
        //user.RoleName = "user";
        _dbContext.Users.Add(user);
        _dbContext.SaveChanges();
    }
}