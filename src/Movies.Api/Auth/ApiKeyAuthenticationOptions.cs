using Microsoft.AspNetCore.Authentication;

namespace MoviesApi.Auth;

public class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
{
    public const string DefaultScheme = "ApiKey";
    public static string Scheme => DefaultScheme;
    public const string ApiKeyHeaderName = "X-Api-Key";
}
