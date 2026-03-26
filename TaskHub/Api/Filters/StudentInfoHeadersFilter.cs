using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Filters;

public class StudentInfoHeadersFilter : Attribute, IActionFilter
{
    public void OnActionExecuted(ActionExecutedContext context)
    {
        context.HttpContext.Response.Headers.Append("X-Student-Name", "Mannapov Kamil Aidarovich");
        context.HttpContext.Response.Headers.Append("X-Student-Group", "RI-240946");
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
    }
}