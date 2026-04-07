using DockerDemo.Data;
using DockerDemo.Models;
using Microsoft.EntityFrameworkCore;

public class ItemRepository : IItemRepository
{
    private readonly AppDbContext _db;

    public ItemRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Item>> GetAllAsync()
    {
        return await _db.Items.ToListAsync();
    }

    public async Task<Item?> GetByIdAsync(int id)
    {
        return await _db.Items.FindAsync(id);
    }

    public async Task<Item> AddAsync(Item item)
    {
        _db.Items.Add(item);
        await _db.SaveChangesAsync();
        return item;
    }

    public async Task<bool> UpdateAsync(int id, Item updatedItem)
    {
        var item = await _db.Items.FindAsync(id);
        if (item is null) return false;

        item.Name = updatedItem.Name;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item is null) return false;

        _db.Items.Remove(item);
        await _db.SaveChangesAsync();
        return true;
    }
}