using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace StudentManagementSystem.Filters
{
    public class LogActionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            Debug.WriteLine($"[START] Action: {context.ActionDescriptor.DisplayName}");
            base.OnActionExecuting(context);
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            Debug.WriteLine($"[END] Action: {context.ActionDescriptor.DisplayName}");
            base.OnActionExecuted(context);
        }
    }
}
