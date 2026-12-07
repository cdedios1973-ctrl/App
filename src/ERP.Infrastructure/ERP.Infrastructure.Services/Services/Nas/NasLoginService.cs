using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using ERP.Application.Modules.Nas.Service;
using ERP.Domain.Entity.AppConfig;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Infrastructure.Services.Nas;

public class NasLoginService : INasLoginService
{
    private readonly INasSessionContext _nasSessionContext;
    private readonly INasConfig _nasConfig;
    private readonly HttpClient _httpClient;

    public NasLoginService(INasConfig nasConfig, INasSessionContext nasSessionContext, HttpClient httpClient)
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

        if (nasUserName == null || nasPassword == null)
            return;

        var credentials = new
        {
            username = nasUserName,
            password = nasPassword
        };

        // TODO : Revisar para AOT
        using var response = await this._httpClient.PostAsJsonAsync("api/login", credentials);
        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadAsStringAsync();

        this._nasSessionContext.SetAuthToken(token);
        this._httpClient.DefaultRequestHeaders.Remove("X-Auth"); // <--
        this._httpClient.DefaultRequestHeaders.Add("X-Auth", token); // <--
    }
}