using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace TaskTracker.Filters
{
    public class ValidateModelAttribute : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            foreach (var argument in context.ActionArguments.Values)
            {
                if (argument is null)
                    continue;

                var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());

                var validator = context.HttpContext.RequestServices.GetService(validatorType) as IValidator;
                if (validator is null)
                    continue;

                var result = await validator.ValidateAsync(new ValidationContext<object>(argument));
                if (result.IsValid)
                    continue;

                foreach (var error in result.Errors)
                    context.ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

                var apiBehaviorOptions = context.HttpContext.RequestServices
                    .GetRequiredService<IOptions<ApiBehaviorOptions>>().Value;

                context.Result = apiBehaviorOptions.InvalidModelStateResponseFactory(context);
                return;
            }

            await next();
        }
    }
}
