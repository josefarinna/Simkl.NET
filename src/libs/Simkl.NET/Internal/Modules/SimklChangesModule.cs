namespace SimklNET
{
    public sealed partial class SimklChangesModule
    {
        private readonly SimklContext _context;

        internal SimklChangesModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private Task<SimklResponse<SimklChanges>> GetChangesImplAsync(DateTime? dateFrom, SimklChangesType? types, CancellationToken cancellationToken)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklChanges>(_context, new ChangesGetRequest { DateFrom = dateFrom, Type = types },
                cancellationToken);
    }
}
