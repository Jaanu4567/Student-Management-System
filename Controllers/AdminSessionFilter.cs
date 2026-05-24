using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MyMvcApp.Controllers;

public class AdminSessionFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var admin = context.HttpContext.Session.GetString(AccountController.AdminSessionKey);

        if (admin is null)
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
