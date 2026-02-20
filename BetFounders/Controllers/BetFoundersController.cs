using BetFounders.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BetFounders.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BetFoundersController : ControllerBase
    {
        private readonly IBetFoundersService _service;

        public BetFoundersController(IBetFoundersService service)
        {
            _service = service;
        }

        private int CurrentUserId
        {

            get
            {
                var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(idValue) || !int.TryParse(idValue, out var id))
                    throw new InvalidOperationException("User is not online.");

                return id;
            }
        }

        [HttpGet("GetSummary")]
        public async Task<IActionResult> GetSummary()
        {
            var response = _service.GetSummary(CurrentUserId);
            return Ok();
        }

        [HttpGet("GetByDate")]
        public IActionResult GetByDate(DateTime from, DateTime to)
            => Ok(_service.GetByDate(CurrentUserId, from, to));

        [HttpGet("MonthlyChart")]
        public IActionResult MonthlyChart()
            => Ok(_service.GetMonthlyChart(CurrentUserId));

        [HttpGet("DailyChart")]
        public IActionResult DailyChart()
            => Ok(_service.GetDailyChart(CurrentUserId));
    }
}
