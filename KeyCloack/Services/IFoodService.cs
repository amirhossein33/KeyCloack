using KeyCloack.DTOs;

namespace KeyCloack.Services;

public interface IFoodService
{
    Task<IEnumerable<FoodResponseDto>> GetAllFoodsAsync();
    Task<FoodResponseDto?> GetFoodByIdAsync(int id);
    Task<FoodResponseDto> CreateFoodAsync(CreateFoodDto dto);
    Task<FoodResponseDto?> UpdateFoodAsync(int id, UpdateFoodDto dto);
    Task<bool> DeleteFoodAsync(int id);
}
