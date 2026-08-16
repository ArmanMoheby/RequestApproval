namespace RequestApproval.Application.Common.Constants;

public static class RateLimitConstants
{
    public const string PaymentEndpointRateLimitKey = nameof(PaymentEndpointRateLimitKey);
    public const string AddToCartEndpointRateLimitKey = nameof(AddToCartEndpointRateLimitKey);
    public const string UserSearchingRateLimitKey = nameof(UserSearchingRateLimitKey);
    public const string LoginEndpointRateLimitKey = nameof(LoginEndpointRateLimitKey);
}