using Orchestra.Api.Modules.Projects;

namespace Orchestra.Api.Modules.Import;

/// <summary>Plan 0015 D11: the import a moving run asked for, run outside the request that reported it.
/// One scope per batch; a project that left the registry in the meantime is skipped, and a failed import
/// is logged and the loop goes on — as <see cref="ImportHostedService"/> does.</summary>
public sealed class ImportQueueService(
    ImportQueue queue,
    IServiceScopeFactory scopes,
    ILogger<ImportQueueService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            IReadOnlyList<string> batch;

            try
            {
                batch = await queue.TakeAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            try
            {
                using var scope = scopes.CreateScope();

                var imports = scope.ServiceProvider.GetRequiredService<ImportService>();
                var registry = scope.ServiceProvider.GetRequiredService<ProjectRegistry>();

                foreach (var projectId in batch)
                {
                    var project = registry.Find(projectId);

                    if (project is null)
                    {
                        continue;
                    }

                    try
                    {
                        // Waits for the import gate: a running import delays this one, it loses nothing.
                        await imports.ImportOneAsync(project, stoppingToken);
                    }
                    catch (Exception exception) when (exception is not OperationCanceledException)
                    {
                        logger.LogError(exception, "The import after an event failed for {Project}.", projectId);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "The import after an event failed.");
            }
        }
    }
}
