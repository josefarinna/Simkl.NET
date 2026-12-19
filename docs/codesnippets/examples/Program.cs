using Spectre.Console.Cli;
using Simkl.NET.Examples;

var app = new CommandApp();

app.Configure(config =>
{
    _ = config.AddCommand<RunAuthExampleCommand>(Constants.Commands.AuthCommand)
        .WithExample(Constants.Commands.AuthCommand, Constants.Commands.Auth.DeviceExample)
        .WithExample(Constants.Commands.AuthCommand, Constants.Commands.Auth.OAuthExample);

    _ = config.AddBranch(Constants.Commands.ModuleCommand,
        module =>
        {
            module.SetDescription("Run module examples.");

            _ = module.AddCommand<RunSyncModuleExampleCommand>(Constants.Commands.Modules.SyncModuleCommand)
                .WithExample(Constants.Commands.ModuleCommand, Constants.Commands.Modules.SyncModuleCommand,
                             Constants.Commands.Modules.Sync.Library)
                .WithExample(Constants.Commands.ModuleCommand, Constants.Commands.Modules.SyncModuleCommand,
                             Constants.Commands.Modules.Sync.Incremental)
                .WithExample(Constants.Commands.ModuleCommand, Constants.Commands.Modules.SyncModuleCommand,
                             Constants.Commands.Modules.Sync.History);

            _ = module.AddCommand<RunSearchModuleExampleCommand>(Constants.Commands.Modules.SearchModuleCommand)
                .WithExample(Constants.Commands.ModuleCommand, Constants.Commands.Modules.SearchModuleCommand);

            _ = module.AddCommand<RunCatalogExampleCommand>(Constants.Commands.Modules.CatalogCommand)
                .WithExample(Constants.Commands.ModuleCommand, Constants.Commands.Modules.CatalogCommand);
        });

    _ = config.AddCommand<RunSerializationCommand>(Constants.Commands.SerializationCommand)
        .WithExample(Constants.Commands.SerializationCommand);
});

return app.Run(args);
