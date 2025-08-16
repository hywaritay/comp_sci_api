using CompSci.Domain.Infrastructure;
using CompSci.Domain.Infrastructure.Repository;

namespace CompSci.Domain.Middleware;

public class UserGuardMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context, IApiUserRepository userRepository, IHttpContextAccessor httpContextAccessor, CompSciContext compSciContext)
    {
        try
        {
            if (context.Request.Path.ToString().StartsWith("/api/secure"))
            {
            }
        }
        catch (Exception e)
        {
            context.Response.StatusCode = 401;
            return;
        }
        await next(context);
    }
}