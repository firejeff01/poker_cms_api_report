using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;

namespace Poker.CMS.Report.Api.Filters
{
    public class ModulePermissionFilter : IAsyncActionFilter
    {
        private readonly User _user;

        public ModulePermissionFilter(ICurrentUserService currentUserService)
        {
            _user = currentUserService.User;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var moduleAttribute = context.ActionDescriptor.EndpointMetadata.OfType<Module>().FirstOrDefault();

            if (moduleAttribute == null || string.IsNullOrEmpty(moduleAttribute.ModuleName))
            {
                await next();
                return;
            }

            if (!int.TryParse(context.HttpContext.User?.Identity?.Name, out var uid))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            if (_user.IsAuthenticated == false)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var hasPermission = _user.HasPermission(moduleAttribute.ModuleName);

            if (!hasPermission)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            await next();
        }
    }
}