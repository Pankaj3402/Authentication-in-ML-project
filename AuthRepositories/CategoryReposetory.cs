using Microsoft.EntityFrameworkCore;
public class CategoryReposetory : ICategoryRepository
{
    AuthDbContext _dbContext;

    public CategoryReposetory(AuthDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Create(Category category)
    {
        _dbContext.categories.Add(category);
        _dbContext.SaveChanges();
    }

    public void Delete(int id)
    {
        Category cat = _dbContext.categories.Find(id);
        _dbContext.categories.Remove(cat);
        _dbContext.SaveChanges();
    }

    public List<Category> GetAll()
    {
       return _dbContext.categories.ToList();
    }

    public Category GetById(int id)
    {
        return _dbContext.categories.Find(id);
    }

    public void Update(Category category)
    {
        _dbContext.Attach(category);
        _dbContext.Entry(category).State=EntityState.Modified;

        _dbContext.SaveChanges();

    }
}
