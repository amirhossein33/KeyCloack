using KeyCloack.DTOs;

namespace KeyCloack.Mappers;

public static class FoodMapper
{
    public static FoodResponseDto ToDto(this Food food)
    {
  return new FoodResponseDto
     {
    Id = food.Id,
            Name = food.Name,
            Price = food.Price,
   Description = food.Description,
            CreatedAt = food.CreatedAt
        };
    }

    public static Food ToEntity(this CreateFoodDto dto)
    {
   return new Food
        {
   Name = dto.Name,
            Price = dto.Price,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
      };
    }

    public static void UpdateEntity(this Food food, UpdateFoodDto dto)
    {
        food.Name = dto.Name;
    food.Price = dto.Price;
        food.Description = dto.Description;
  }
}
