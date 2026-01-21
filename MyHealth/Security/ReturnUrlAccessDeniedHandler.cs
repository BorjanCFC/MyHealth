using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;

namespace MyHealth.Security;

public sealed class ReturnUrlAccessDeniedHandler : IAuthorizationMiddlewareResultHandler
{
	private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

	public async Task HandleAsync(
		RequestDelegate next,
		HttpContext context,
		AuthorizationPolicy policy,
		PolicyAuthorizationResult authorizeResult)
	{
		if (authorizeResult.Forbidden)
		{
			var referer = context.Request.Headers.Referer.ToString();
			if (!string.IsNullOrWhiteSpace(referer))
			{
				context.Response.Redirect(referer);
				return;
			}

			context.Response.Redirect("/");
			return;
		}

		await _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
	}
}