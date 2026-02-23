using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.Filters
{
    public class CheckCurrentUserExpiryDateTime :ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.HttpContext.User == null)
                throw new ArgumentNullException("context.HttpContext.User is null ");
            DateTime ExpiryDateTime= System.DateTime.UtcNow; ;
            if (context.HttpContext.User.HasClaim(c => c.Type == "MyTailor:ExpiryDateTime"))
            {
                ExpiryDateTime = Convert.ToDateTime(context.HttpContext.User.Claims.Where(c => c.Type == "MyTailor:ExpiryDateTime").FirstOrDefault().Value);             
            }
            if (System.DateTime.UtcNow >= ExpiryDateTime)
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status402PaymentRequired;
                context.Result = new ContentResult()
                {
                    Content = "The user validity has been expired "
                };
                return;
            }
            base.OnActionExecuting(context);
        }
    }
}
