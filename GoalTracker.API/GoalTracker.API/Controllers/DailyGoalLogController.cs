using GoalTracker.Core.DTOs.DailyGoalLog;
using GoalTracker.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoalTracker.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DailyGoalLogController : ControllerBase
    {
        private readonly ILogger<DailyGoalLogController> _logger;
        private readonly IDailyGoalLog _dailyGoalLog;

        public DailyGoalLogController(IDailyGoalLog dailyGoalLog, ILogger<DailyGoalLogController> logger)
        {
            _dailyGoalLog = dailyGoalLog;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateDailyGoalLog([FromBody] CreateDailyGoalLogDto dailyGoalLogDto)
        {
            var response = await _dailyGoalLog.CreateAsync(dailyGoalLogDto);
            return Ok(response);
        }
    }
}
