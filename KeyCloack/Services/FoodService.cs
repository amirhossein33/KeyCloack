using KeyCloack.DTOs;
using KeyCloack.Mappers;
using Microsoft.EntityFrameworkCore;

namespace KeyCloack.Services;

public class FoodService : IFoodService
{
    private readonly AppDbContext _context;

    public FoodService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<FoodResponseDto>> GetAllFoodsAsync()
    {
        var foods = await _context.Foods
         .AsNoTracking()
            .ToListAsync();

        return foods.Select(f => f.ToDto());
    }

    public async Task<FoodResponseDto?> GetFoodByIdAsync(int id)
    {
     var food = await _context.Foods
    .AsNoTracking()
    .FirstOrDefaultAsync(f => f.Id == id);

  return food?.ToDto();
    }

    public async Task<FoodResponseDto> CreateFoodAsync(CreateFoodDto dto)
    {
var food = dto.ToEntity();

        _context.Foods.Add(food);
  await _context.SaveChangesAsync();

        return food.ToDto();
    }

    public async Task<FoodResponseDto?> UpdateFoodAsync(int id, UpdateFoodDto dto)
    {
        var food = await _context.Foods.FindAsync(id);

  if (food is null)
       return null;

        food.UpdateEntity(dto);
        await _context.SaveChangesAsync();

  return food.ToDto();
    }

    public async Task<bool> DeleteFoodAsync(int id)
    {
        var food = await _context.Foods.FindAsync(id);

        if (food is null)
          return false;

        _context.Foods.Remove(food);
        await _context.SaveChangesAsync();

        return true;
    }
}
