using Spectre.Console;
using Spectre.Console.Cli;
using System.ComponentModel;
using Simkl.NET.Examples.Authentication;
using Simkl.NET.Examples.Modules.Sync;
using Simkl.NET.Examples.Serialization;

namespace Simkl.NET.Examples;

public sealed class ExampleSettings : CommandSettings
{
    [Description("The name of a specific example.")]
    [CommandArgument(0, "[EXAMPLE_NAME]")]
    public string ExampleName { get; set; } = string.Empty;

    public override ValidationResult Validate()
        => string.IsNullOrEmpty(ExampleName) ? ValidationResult.Error("No valid example name.") : ValidationResult.Success();
}

[Description("Run authentication examples.")]
public sealed class RunAuthExampleCommand : AsyncCommand<ExampleSettings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, ExampleSettings settings, CancellationToken cancellationToken)
    {
        switch (settings.ExampleName)
        {
            case Constants.Commands.Auth.DeviceExample:
                await AuthenticationDeviceExample.RunAsync();
                break;
            case Constants.Commands.Auth.OAuthExample:
                await AuthenticationOAuthExample.RunAsync();
                break;
            default:
                AnsiConsole.MarkupLine($"[red]Unknown example:[/] {Markup.Escape(settings.ExampleName)}");
                return 1;
        }

        return 0;
    }
}

[Description("Run sync module examples.")]
public sealed class RunSyncModuleExampleCommand : AsyncCommand<ExampleSettings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, ExampleSettings settings, CancellationToken cancellationToken)
    {
        switch (settings.ExampleName)
        {
            case Constants.Commands.Modules.Sync.Library:
                await SyncLibraryExample.RunAsync();
                break;
            default:
                AnsiConsole.MarkupLine($"[red]Unknown example:[/] {Markup.Escape(settings.ExampleName)}");
                return 1;
        }

        return 0;
    }
}

[Description("Run serialization examples.")]
public sealed class RunSerializationCommand : Command
{
    public override int Execute(CommandContext context, CancellationToken cancellationToken)
    {
        SerializationExample.Run();
        return 0;
    }
}
