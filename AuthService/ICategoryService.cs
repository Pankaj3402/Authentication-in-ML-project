public interface ICategoryService
{
    List<CategoryViewModel> GetAll();

    CategoryViewModel GetById(int id);

    void Create(CategoryViewModel category);

    void Update(CategoryViewModel category);

    void Delete(int id);
}