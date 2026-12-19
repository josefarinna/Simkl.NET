namespace Simkl.NET.Examples;

internal static class Constants
{
    internal static class Commands
    {
        internal const string AuthCommand = "auth";

        internal const string ModuleCommand = "module";

        internal const string SerializationCommand = "serialization";

        internal static class Auth
        {
            internal const string DeviceExample = "device";

            internal const string OAuthExample = "oauth";
        }

        internal static class Modules
        {
            internal const string SyncModuleCommand = "sync";

            internal const string SearchModuleCommand = "search";

            internal const string CatalogCommand = "catalog";

            internal static class Sync
            {
                internal const string Library = "library";

                internal const string Incremental = "incremental";

                internal const string History = "history";
            }
        }
    }
}
