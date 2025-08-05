using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TutorAPI.Data;
using TutorAPI.Models;
using TutorAPI.Models.DTOs;
using TutorAPI.Services.Interfaces;

namespace TutorAPI.Services
{
    public class CalendarService : ICalendarService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CalendarService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CalendarEventDto>> GetUserEventsAsync(string userId)
        {
            var events = await _context.CalendarEvents
                .Where(e => e.UserId == userId)
                .OrderBy(e => e.Date)
                .ToListAsync();

            return _mapper.Map<IEnumerable<CalendarEventDto>>(events);
        }

        public async Task<IEnumerable<CalendarEventDto>> GetEventsByDateRangeAsync(string userId, DateTime startDate, DateTime endDate)
        {
            var events = await _context.CalendarEvents
                .Where(e => e.UserId == userId && e.Date >= startDate && e.Date <= endDate)
                .OrderBy(e => e.Date)
                .ToListAsync();

            return _mapper.Map<IEnumerable<CalendarEventDto>>(events);
        }

        public async Task<CalendarEventDto?> GetEventByIdAsync(string eventId, string userId)
        {
            var calendarEvent = await _context.CalendarEvents
                .FirstOrDefaultAsync(e => e.Id == eventId && e.UserId == userId);

            return calendarEvent != null ? _mapper.Map<CalendarEventDto>(calendarEvent) : null;
        }

        public async Task<CalendarEventDto> CreateEventAsync(CreateCalendarEventDto createDto, string userId)
        {
            var calendarEvent = _mapper.Map<CalendarEvent>(createDto);
            calendarEvent.Id = Guid.NewGuid().ToString();
            calendarEvent.UserId = userId;
            calendarEvent.DateCreated = DateTime.UtcNow;

            _context.CalendarEvents.Add(calendarEvent);
            await _context.SaveChangesAsync();

            return _mapper.Map<CalendarEventDto>(calendarEvent);
        }

        public async Task<CalendarEventDto?> UpdateEventAsync(string eventId, CreateCalendarEventDto updateDto, string userId)
        {
            var calendarEvent = await _context.CalendarEvents
                .FirstOrDefaultAsync(e => e.Id == eventId && e.UserId == userId);

            if (calendarEvent == null)
                return null;

            calendarEvent.Title = updateDto.Title;
            calendarEvent.Date = updateDto.Date;
            calendarEvent.Priority = updateDto.Priority;
            calendarEvent.Description = updateDto.Description;

            await _context.SaveChangesAsync();
            return _mapper.Map<CalendarEventDto>(calendarEvent);
        }

        public async Task<bool> DeleteEventAsync(string eventId, string userId)
        {
            var calendarEvent = await _context.CalendarEvents
                .FirstOrDefaultAsync(e => e.Id == eventId && e.UserId == userId);

            if (calendarEvent == null)
                return false;

            _context.CalendarEvents.Remove(calendarEvent);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
