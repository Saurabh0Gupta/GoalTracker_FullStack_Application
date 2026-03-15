using GoalTracker.Core.DTOs.Goal;
using GoalTracker.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GoalTracker.API.Controllers.GoalController
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class GoalsController : ControllerBase
    {
        private readonly IGoalService _goalService;

        public GoalsController(IGoalService goalService)
        {
            _goalService = goalService;
        }

        private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> GetMyGoals()
        {
            var goals = await _goalService.GetUserGoalsAsync(GetUserId());
            return Ok(goals);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetGoal(Guid id)
        {
            var goal = await _goalService.GetGoalByIdAsync(id, GetUserId());
            return Ok(goal);
        }

        [HttpPost]
        public async Task<IActionResult> CreateGoal([FromBody] CreateGoalDto dto)
        {
            var goal = await _goalService.CreateGoalAsync(dto, GetUserId());
            return CreatedAtAction(nameof(GetGoal), new { id = goal.Id }, goal);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGoal(Guid id, [FromBody] UpdateGoalDto dto)
        {
            var goal = await _goalService.UpdateGoalAsync(id, dto, GetUserId());
            return Ok(goal);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGoal(Guid id)
        {
            await _goalService.DeleteGoalAsync(id, GetUserId());
            return NoContent();
        }

        [HttpGet("{id}/stats")]
        public async Task<IActionResult> GetGoalStats(Guid id)
        {
            var stats = await _goalService.GetGoalStatsAsync(id, GetUserId());
            return Ok(stats);
        }

        [HttpGet("overallStats")]
        public async Task<IActionResult> GetOverallStats()
        {
            var stats = await _goalService.GetOverallStatsAsync(GetUserId());
            return Ok(stats);
        }

        [HttpGet("goalByUserId/{id}")]
        public async Task<IActionResult> GetGoalByUserId(Guid id)
        {
            if (id != GetUserId())
                return Forbid();

            var allgoals = await _goalService.GetGoalByUserIdAsync(id);
            return Ok(allgoals);
        }
    }
}
