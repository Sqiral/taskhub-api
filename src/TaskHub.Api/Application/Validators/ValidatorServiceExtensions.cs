using FluentValidation;
using TaskHub.Api.Application.Validators.TaskValidators;

namespace TaskHub.Api.Application.Validators
{
    public static class ValidatorServiceExtensions
    {
        public static IServiceCollection AddApplicationValidators(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<RequestTaskDtoValidator>();

            return services;
        }
    }
}
