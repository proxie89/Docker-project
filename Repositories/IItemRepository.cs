using DockerDemo.Models;

public interface IItemRepository
{
    Task<List<Item>> GetAllAsync();
    Task<Item?> GetByIdAsync(int id);
    Task<Item> AddAsync(Item item);
    Task<bool> UpdateAsync(int id, Item item);
    Task<bool> DeleteAsync(int id);
}