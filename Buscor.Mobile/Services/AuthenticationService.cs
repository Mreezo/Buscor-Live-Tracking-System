
using Microsoft.Identity.Client;

namespace Buscor.Mobile.Services;

public class AuthenticationService
{
    private readonly IPublicClientApplication _msalClient;

    private readonly string[] _scopes =
    {
        "api://6ff17b54-e20b-4caa-a66f-a1335953ee39/access_as_user"
    };

    public AuthenticationService()
    {
        _msalClient = PublicClientApplicationBuilder
            .Create("ef248ea5-5790-4e82-b452-aa8503e6adee")
            .WithAuthority(
                AzureCloudInstance.AzurePublic,
                "875a7593-d47f-4799-a1f2-3f5dc8aace24")
            .WithRedirectUri("http://localhost")
            .Build();
    }

    public async Task<AuthenticationResult> SignInAsync()
    {
        var accounts = await _msalClient.GetAccountsAsync();

        try
        {
            return await _msalClient
                .AcquireTokenSilent(_scopes, accounts.FirstOrDefault())
                .ExecuteAsync();
        }
        catch (MsalUiRequiredException)
        {
            return await _msalClient
                .AcquireTokenInteractive(_scopes)
                .WithUseEmbeddedWebView(false)
                .ExecuteAsync();
        }
    }
}

