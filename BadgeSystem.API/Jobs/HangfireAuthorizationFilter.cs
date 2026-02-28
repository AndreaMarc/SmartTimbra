using Hangfire.Dashboard;

namespace BadgeSystem.API.Jobs;

public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();

        // Solo Admin possono accedere alla dashboard Hangfire
        return httpContext.User.IsInRole("Admin");
    }
}
