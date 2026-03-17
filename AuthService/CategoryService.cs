
using AutoMapper;

public class CategoryService : ICategoryService
{
    ICategoryRepository _catRepo;
    IMapper _mapper;

    public CategoryService(ICategoryRepository catRepo ,IMapper mapper)
    {
        _catRepo = catRepo;
        _mapper = mapper;
    }

    public void Create(CategoryViewModel category)
    {
        _catRepo.Create(_mapper.Map<Category>(category));
    }

    public void Delete(int id)
    {
        _catRepo.Delete(id);
    }

    public List<CategoryViewModel> GetAll()
    {
        return _mapper.Map<List<CategoryViewModel>>(_catRepo.GetAll());
    }

    public CategoryViewModel GetById(int id)
    {
        return _mapper.Map<CategoryViewModel>(_catRepo.GetById(id));
    }

    public void Update(CategoryViewModel category)
    {
        _catRepo.Update(_mapper.Map<Category>(category));
    }
}