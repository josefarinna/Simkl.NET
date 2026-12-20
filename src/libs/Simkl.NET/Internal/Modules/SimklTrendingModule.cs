namespace SimklNET
{
    public sealed partial class SimklTrendingModule
    {
        private readonly SimklContext _context;

        internal SimklTrendingModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

    }
}
