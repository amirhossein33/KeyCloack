using KeyCloack.DTOs;
using KeyCloack.Services;
using Microsoft.AspNetCore.Mvc;

namespace KeyCloack.Controllers;

[ApiController]
[Route("[controller]")] // ??? api/
[Produces("application/json")]
public class FoodsController : ControllerBase
{
    private readonly IFoodService _foodService;

    public FoodsController(IFoodService foodService)
    {
        _foodService = foodService;
    }

    /// <summary>
    /// Get all foods
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FoodResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<FoodResponseDto>>> GetAllFoods()
    {
        var foods = await _foodService.GetAllFoodsAsync();
        return Ok(foods);
    }

    /// <summary>
    /// Get a food by ID
    /// </summary>
    /// <param name="id">Food ID</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(FoodResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FoodResponseDto>> GetFoodById(int id)
    {
        var food = await _foodService.GetFoodByIdAsync(id);

        if (food is null)
            return NotFound(new { Message = $"Food with ID {id} not found." });

        return Ok(food);
    }

    /// <summary>
    /// Create a new food
    /// </summary>
    /// <param name="dto">Food creation data</param>
    [HttpPost]
    [ProducesResponseType(typeof(FoodResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FoodResponseDto>> CreateFood([FromBody] CreateFoodDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var food = await _foodService.CreateFoodAsync(dto);

        return CreatedAtAction(
            nameof(GetFoodById),
            new { id = food.Id },
            food);
    }

    /// <summary>
    /// Update an existing food
    /// </summary>
    /// <param name="id">Food ID</param>
    /// <param name="dto">Food update data</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(FoodResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FoodResponseDto>> UpdateFood(int id, [FromBody] UpdateFoodDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var food = await _foodService.UpdateFoodAsync(id, dto);

        if (food is null)
            return NotFound(new { Message = $"Food with ID {id} not found." });

        return Ok(food);
    }

    /// <summary>
    /// Delete a food
    /// </summary>
    /// <param name="id">Food ID</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteFood(int id)
    {
        var deleted = await _foodService.DeleteFoodAsync(id);

        if (!deleted)
            return NotFound(new { Message = $"Food with ID {id} not found." });

        return NoContent();
    }
}
