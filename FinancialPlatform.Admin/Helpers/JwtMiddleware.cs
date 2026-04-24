using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FinancialPlatform.Admin.Helpers;

namespace FinancialPlatform.Admin.Authorization
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        //public async Task Invoke(HttpContext context, IUserService userService, IJwtUtils jwtUtils)
        //{
        //    var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        //    var userId = jwtUtils.ValidateJwtToken(token);
        //    if (userId != null)
        //    {
        //        // attach user to context on successful jwt validation
        //        context.Items["User"] = userService.GetById(userId);
        //    }

        //    await _next(context);
        //}

        public async Task Invoke(HttpContext context, IJwtUtils jwtUtils)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var userId = jwtUtils.ValidateJwtToken(token);
            if (userId != null)
            {
                // attach user to context on successful jwt validation
                //context.Items["User"] = await _userManager.FindByIdAsync(userId);
            }

            await _next(context);
        }

    }
}
