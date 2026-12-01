using Build.Options;
using Build.Versioning;

using Microsoft.Extensions.Options;

using ModularPipelines;
using ModularPipelines.Context;
using ModularPipelines.DotNet.Options;
using ModularPipelines.Git;

namespace Build.Modules;

[DependsOn<RestoreModule>]
public sealed class BuildModule : Module {
    private readonly BuildOptions _options;
    private readonly BuildVersionFactory _versions;

    public BuildModule(IOptions<BuildOptions> options, BuildVersionFactory versions) {
        _options = options.Value;
        _versions = versions;
    }

    protected override async Task ExecuteAsync(IModuleContext context, CancellationToken cancellationToken) {
        GitRepositoryInfo git = await context.Tools.Git.Information.GetRequiredInfoAsync(cancellationToken);

        foreach(string projectPath in _options.GetProjects()) {
            await context.Tools.DotNet.BuildAsync(
                new DotNetBuildOptions {
                    ProjectSolution = projectPath,
                    Configuration = _options.Configuration,
                    Output = _options.BinDirectory,
                    Properties = [.. _versions.PropertiesFor(git)]
                },
                cancellationToken: cancellationToken);
        }
    }
}