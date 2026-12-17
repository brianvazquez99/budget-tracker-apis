using budget_tracker.models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace budget_tracker
{
    [Route("api/[controller]")]
    [ApiController]
    public class HouseHoldController : ControllerBase
    {
        private readonly HouseHoldService _houseHoldService;
        private readonly CategoryService _categoryService;

        public HouseHoldController(HouseHoldService houseHoldService, CategoryService categoryService)
        {
            _houseHoldService = houseHoldService;
            _categoryService = categoryService;
        }

        [HttpGet("/House")]
        public async Task<ActionResult<List<Category>>>GetHouseId(int householdId)
        {
            var categories = await _categoryService.GetCategories(householdId);

            return Ok(categories);
        }
        [HttpGet("/Categories")]
        public async Task<ActionResult<List<Category>>>GetCategories(int householdId)
        {
            var categories = await _categoryService.GetCategories(householdId);

            return Ok(categories);
        }

        [HttpPost("/Category")]
        public async Task<ActionResult<int>>PostCategory(Category category)
        {
            int catId = await _categoryService.InsertCategory(category);

            return Ok(catId);
        }
    }
}
