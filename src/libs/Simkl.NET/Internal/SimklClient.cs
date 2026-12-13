namespace SimklNET
{
    public sealed partial class SimklClient
    {
        private readonly SimklContext _context;

        internal SimklContext Context => _context;

        internal HttpClientProvider HttpClientProvider
        {
            get => _context.HttpClientProvider;
            set => _context.HttpClientProvider = value;
        }

        internal SimklClient(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }
    }
}
