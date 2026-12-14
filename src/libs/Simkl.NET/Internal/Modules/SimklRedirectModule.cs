namespace SimklNET
{
    public sealed partial class SimklRedirectModule(SimklContext context) : BaseModule(context)
    {
        private Task<SimklResponse<SimklRedirect>> ResolveImplAsync(SimklRedirectParameters parameters, SimklRedirectTarget target,
            CancellationToken cancellationToken)
            => RequestHandler.ExecuteRedirectRequestAsync(_context, CreateRequest(parameters, target), cancellationToken);

        private string CreateRedirectUrlImpl(SimklRedirectParameters parameters, SimklRedirectTarget target)
            => RequestHandler.BuildRequestUrl(_context, CreateRequest(parameters, target));

        private static RedirectGetRequest CreateRequest(SimklRedirectParameters parameters, SimklRedirectTarget target)
        {
            ArgumentValidator.ThrowIfNull(parameters);

            if (!parameters.HasItemIdentifier)
                throw new ArgumentException("at least one ID or the title must be set", nameof(parameters));

            return new RedirectGetRequest
            {
                To = target,
                SimklID = parameters.SimklID,
                IMDBID = parameters.IMDBID,
                TMDBID = parameters.TMDBID,
                TVDBID = parameters.TVDBID,
                MALID = parameters.MALID,
                AniDBID = parameters.AniDBID,
                AniListID = parameters.AniListID,
                KitsuID = parameters.KitsuID,
                LiveChartID = parameters.LiveChartID,
                AniSearchID = parameters.AniSearchID,
                AnimePlanetID = parameters.AnimePlanetID,
                CrunchyrollID = parameters.CrunchyrollID,
                NetflixID = parameters.NetflixID,
                HuluID = parameters.HuluID,
                Title = parameters.Title,
                Year = parameters.Year,
                Type = parameters.Type,
                Season = parameters.Season,
                Episode = parameters.Episode,
                EpisodeTitle = parameters.EpisodeTitle
            };
        }
    }
}
