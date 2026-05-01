namespace todoList.Middleware;

public class BasicAuthMiddleware
{

    private readonly RequestDelegate _next;

    public BasicAuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }

}