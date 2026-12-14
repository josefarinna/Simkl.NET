namespace SimklNET
{
    // -------------------------------------------------------
    // GET Requests (static files of data.simkl.in)
    // -------------------------------------------------------

    [SimklGetRequest("discover/trending/{period:SimklTrendingPeriod!!}_{size:SimklTrendingSize!!}.json")]
    internal sealed partial class TrendingGetRequest
    {
        internal override bool IsDataRequest => true;
    }

    [SimklGetRequest("discover/trending/{type:SimklMediaType!!}/{period:SimklTrendingPeriod!!}_{size:SimklTrendingSize!!}.json")]
    internal sealed partial class TrendingItemsGetRequest
    {
        internal override bool IsDataRequest => true;
    }

    [SimklGetRequest("discover/trending/{type:SimklMediaType!!}/genre/index.json")]
    internal sealed partial class TrendingGenresGetRequest
    {
        internal override bool IsDataRequest => true;
    }

    [SimklGetRequest("discover/trending/{type:SimklMediaType!!}/genre/{genre!!}_month_500.json")]
    internal sealed partial class TrendingGenreItemsGetRequest
    {
        internal override bool IsDataRequest => true;
    }

    [SimklGetRequest("discover/dvd/releases_{size:SimklTrendingSize!!}.json")]
    internal sealed partial class TrendingDVDReleasesGetRequest
    {
        internal override bool IsDataRequest => true;
    }
}
