namespace SimklNET
{
    public sealed partial class SimklChangesModule(SimklContext context) : BaseModule(context)
    {
        private Task<SimklResponse<SimklChanges>> GetChangesImplAsync(DateTime? dateFrom, SimklChangesType? types, CancellationToken cancellationToken)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklChanges>(_context, new ChangesGetRequest { DateFrom = dateFrom, Type = types },
                cancellationToken);
    }
}
