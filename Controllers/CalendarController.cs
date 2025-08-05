using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TutorAPI.Models.DTOs;
using TutorAPI.Services.Interfaces;

namespace TutorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CalendarController : ControllerBase
    {
        private readonly ICalendarService _calendarService;

        public CalendarController(ICalendarService calendarService)
        {
            _calendarService = calendarService;
        }

        private string GetUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException("User ID not found");

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CalendarEventDto>>> GetEvents()
        {
            try
            {
                var userId = GetUserId();
                var events = await _calendarService.GetUserEventsAsync(userId);
                return Ok(events);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving events", error = ex.Message });
            }
        }

        [HttpGet("range")]
        public async Task<ActionResult<IEnumerable<CalendarEventDto>>> GetEventsByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var userId = GetUserId();
                var events = await _calendarService.GetEventsByDateRangeAsync(userId, startDate, endDate);
                return Ok(events);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving events by date range", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CalendarEventDto>> GetEvent(string id)
        {
            try
            {
                var userId = GetUserId();
                var calendarEvent = await _calendarService.GetEventByIdAsync(id, userId);

                if (calendarEvent == null)
                    return NotFound(new { message = "Event not found" });

                return Ok(calendarEvent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the event", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<CalendarEventDto>> CreateEvent([FromBody] CreateCalendarEventDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = GetUserId();
                var calendarEvent = await _calendarService.CreateEventAsync(createDto, userId);
                return CreatedAtAction(nameof(GetEvent), new { id = calendarEvent.Id }, calendarEvent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the event", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CalendarEventDto>> UpdateEvent(string id, [FromBody] CreateCalendarEventDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = GetUserId();
                var calendarEvent = await _calendarService.UpdateEventAsync(id, updateDto, userId);

                if (calendarEvent == null)
                    return NotFound(new { message = "Event not found" });

                return Ok(calendarEvent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the event", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(string id)
        {
            try
            {
                var userId = GetUserId();
                var result = await _calendarService.DeleteEventAsync(id, userId);

                if (!result)
                    return NotFound(new { message = "Event not found" });

                return Ok(new { message = "Event deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the event", error = ex.Message });
            }
        }
    }
}
