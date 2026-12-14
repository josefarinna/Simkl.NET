namespace SimklNET
{
    // -------------------------------------------------------
    // GET Requests (static files of data.simkl.in)
    // -------------------------------------------------------

    [SimklGetRequest("calendar/v2/{type:SimklCalendarType!!}.json")]
    internal sealed partial class CalendarGetRequest
    {
        internal override bool IsDataRequest => true;
    }

    [SimklGetRequest("calendar/v2/{year:uint!!}/{month:uint!!}/{type:SimklCalendarType!!}.json")]
    internal sealed partial class CalendarMonthGetRequest
    {
        internal override bool IsDataRequest => true;
    }
}
