using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;

using ERP.Application.Modules.Nas.Service;
using ERP.Domain.Entity.AppConfig;
using ERP.Domain.Interfaces.Authentication;
using ERP.Infrastructure.Services.Nas.Models;

namespace ERP.Infrastructure.Services.Nas;

public class NasLoginService : INasLoginService
{
    private readonly INasSessionContext _nasSessionContext;
    private readonly INasConfig _nasConfig;
    private readonly HttpClient _httpClient;

    public NasLoginService(HttpClient httpClient, INasConfig nasConfig, INasSessionContext nasSessionContext)
    {
        this._nasConfig = nasConfig ?? throw new ArgumentNullException(nameof(nasConfig));
        this._nasSessionContext = nasSessionContext ?? throw new ArgumentNullException(nameof(nasSessionContext));
        this._httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task AuthenticateNasAsync()
    {
        // TODO : Mover a secrets. Ahora lo tengo en (INasConfig) AppConfigEntity
        string? nasUserName = this._nasConfig.NasConfiguration?.NasUsername;
        string? nasPassword = this._nasConfig.NasConfiguration?.NasPassword;
        string? nasUri = this._nasConfig.NasConfiguration?.NasHttpAddress;

        if (nasUserName == null || nasPassword == null || nasUri == null)
            return;

        var credentials = new NasLoginRequest(nasUserName, nasPassword);

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{nasUri}api/login")
        {
            Content = JsonContent.Create(credentials, NasJsonContext.Default.NasLoginRequest)
        };

        using var response = await this._httpClient.SendAsync(request);

        // TODO : Revisar para AOT
        //using var response = await this._httpClient.PostAsJsonAsync(nasUri + "api/login", credentials);

        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadAsStringAsync();
        this._nasSessionContext.SetAuthToken(token);

    }
}