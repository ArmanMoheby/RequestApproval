using FluentValidation;
using FluentValidation.Results;

namespace RequestApproval.Application.Common.Extensions;

public static class FluentValidationExtensions
{
    public static Dictionary<string, string[]> GetErrorMessages(this IEnumerable<ValidationFailure> failures)
    {
        return failures.GroupBy(x => x.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.ErrorMessage).ToArray()
            );
    }

    /// <summary>
    ///     Checks the input NationalCode With NationalCode Generation Algorithm
    /// </summary>
    /// <param name="ruleBuilder"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static IRuleBuilderOptions<T, string?> IsValidNationalCode<T>(
        this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder.Must(nationalCode => nationalCode is null || nationalCode.IsValidNationalCode())
            .WithMessage("کدملی وارد شده معتبر نیست");
    }
}