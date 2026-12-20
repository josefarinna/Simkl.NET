namespace SimklNET
{
    public sealed partial class SimklCalendarModule
    {
        private readonly SimklContext _context;

        internal SimklCalendarModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private Task<SimklResponse<SimklCalendar>> GetMonthCalendarImplAsync(SimklCalendarType type, uint year, uint month, CancellationToken cancellationToken)
        {
            if (month is < 1 or > 12)
                throw new ArgumentOutOfRangeException(nameof(month), "month must be between 1 and 12");

            var request = new CalendarMonthGetRequest
            {
                Type = type,
                Year = year,
                Month = month
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklCalendar>(_context, request, cancellationToken);
        }
    }
}
