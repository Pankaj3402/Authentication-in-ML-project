using AutoMapper;

public class MppingProfile : Profile
{
    public MppingProfile()
    {
        CreateMap<Category,CategoryViewModel>().ReverseMap();

        CreateMap<User,UserViewModel>().ReverseMap();
    }

}