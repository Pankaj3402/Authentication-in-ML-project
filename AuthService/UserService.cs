using AutoMapper;

public class UserService : IUserService
{
    IAccountRepository _accountRepository;

    IMapper _mapper;

   

    public UserService(IAccountRepository accountRepository,IMapper mapper)
    {
        _accountRepository = accountRepository;
        _mapper = mapper;
    }

    public List<UserViewModel> GetAllUsers()
    {
        var users = _accountRepository.GetAllUsers();

        return _mapper.Map<List<UserViewModel>>(users);
    }
    public UserViewModel Login(LoginRequestModel login)
    {
        var user=_accountRepository.Login(login.UserName, login.Password);

        return _mapper.Map<UserViewModel>(user);


    }

    public void Register(UserViewModel user)
    {
       var dbUser = _mapper.Map<User>(user);

        _accountRepository.Register(dbUser);
    }
}