using Build.Modules;
using Build.Options;
using Build.Versioning;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

PipelineBuilder builder = Pipeline.CreateBuilder(args);

builder.Services.AddOptions<BuildOptions>()
    .Configure(options => {
        string? configuration = Environment.GetEnvironmentVariable("CONFIGURATION");
        if(!string.IsNullOrWhiteSpace(configuration)) {
            options.Configuration = configuration.Trim();
        }
    });

builder.Services.AddSingleton(static services => {
    BuildOptions options = services.GetRequiredService<IOptions<BuildOptions>>().Value;
    return new BuildVersionFactory(options.SolutionRoot);
});

builder
    .AddModule<CleanModule>()
    .AddModule<RestoreModule>()
    .AddModule<BuildModule>()
    .AddModule<PackageModule>()
    .AddModule<DeployModule>()
    .AddModule<BuildDocsModule>();

await builder.RunAsync();