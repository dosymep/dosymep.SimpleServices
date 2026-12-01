using Build.Options;

using Microsoft.Extensions.Options;

using ModularPipelines;
using ModularPipelines.Context;
using ModularPipelines.FileSystem;

namespace Build.Modules;

[DependsOn<BuildModule>]
public sealed class DeployModule : Module {
    private readonly BuildOptions _options;

    public DeployModule(IOptions<BuildOptions> options) {
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(IModuleContext context, CancellationToken cancellationToken) {
        FolderPath source = context.Files.GetFolder(_options.BinDirectory);
        if(!source.Exists) {
            throw new DirectoryNotFoundException($"Build output was not found: {source.Path}");
        }

        FolderPath destination = context.Files.GetFolder(_options.Bim4EveryoneLibsPath);
        await source.CopyToAsync(destination.Path, cancellationToken);
    }
}