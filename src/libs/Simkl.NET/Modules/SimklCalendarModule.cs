namespace SimklNET
{
    /// <summary>
    /// Provides access to the calendars of airing TV and anime episodes and of movie releases.
    /// <para>
    /// The calendars are static files on Simkl's CDN (<c>data.simkl.in</c>): they need no authorization and are regenerated every 6 hours.
    /// This module reads the v2 files, which replace the older calendar files on 1 February 2027.
    /// </para>
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/calendar">Simkl API Documentation - Calendar</see> section.</para>
    /// </summary>
    public sealed partial class SimklCalendarModule
    {
        /// <summary>Gets the calendar from yesterday to the next 33 days.</summary>
        /// <param name="type">The type of calendar.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklCalendar" />.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="type" /> is unspecified.</exception>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://api.simkl.org/api-reference/calendar">Simkl API Documentation: Calendar</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklCalendar>> GetCalendarAsync(SimklCalendarType type, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklCalendar>(_context, new CalendarGetRequest { Type = type }, cancellationToken);

        /// <summary>Gets the calendar of a month.</summary>
        /// <param name="type">The type of calendar.</param>
        /// <param name="year">The year.</param>
        /// <param name="month">The month, from 1 to 12.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklCalendar" />.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown, if <paramref name="month" /> is not between 1 and 12.</exception>
        /// <exception cref="SimklApiNotFoundException">Thrown, if there is no calendar for the month: the first month is July 2024 and the last is three months from now.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="type" /> is unspecified, or <paramref name="year" /> is zero.</exception>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para>The calendars of the current and the next three months are regenerated every 6 hours, those of the last 12 months once a day, older ones no more.</para>
        /// <para><see href="https://api.simkl.org/api-reference/calendar">Simkl API Documentation: Calendar</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklCalendar>> GetMonthCalendarAsync(SimklCalendarType type, uint year, uint month, CancellationToken cancellationToken = default)
            => GetMonthCalendarImplAsync(type, year, month, cancellationToken);
    }
}
