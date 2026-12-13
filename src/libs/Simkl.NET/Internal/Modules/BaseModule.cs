namespace SimklNET
{
    public class BaseModule
    {
        protected readonly SimklContext _context;

        protected BaseModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }
    }
}
