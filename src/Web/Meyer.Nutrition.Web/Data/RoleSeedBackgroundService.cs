using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Meyer.Nutrition.Web.Data;

internal sealed class RoleSeedBackgroundService(
    IServiceScopeFactory scopeFactory,
    ILogger<RoleSeedBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            using var connectCts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
            connectCts.CancelAfter(TimeSpan.FromSeconds(5));
            if (!await context.Database.CanConnectAsync(connectCts.Token))
            {
                logger.LogWarning("Role seed skipped: database is not reachable.");
                return;
            }

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in new[] { "Admin", "Coach", "Athlete" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Host shutdown.
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Role seed skipped: database connection probe timed out.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Role seed failed (database may still be starting).");
        }
    }
}
