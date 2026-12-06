using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

using ERP.Application.Modules.Nas;
using ERP.Application.Modules.Nas.Repository;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Infrastructure.Services.Nas;

// TODO : cambiar el login de nas a servicio de login NAS.
public class NasReadRepository : INasReadRepository
{
    private readonly INasSessionContext _nasSessionContext;
    private readonly HttpClient _httpClient;
    
    // TODO : Interfaz
    public NasReadRepository(INasSessionContext nasSessionContext, HttpClient httpClient)
    {
        this._nasSessionContext = nasSessionContext ?? throw new ArgumentNullException(nameof(nasSessionContext));
        this._httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<List<NasDocumentDto>> SearchByEntityIdentityAsync(NasFilterDto filter)
    {
        this._nasSessionContext.EnsureReadAccess();

        if (filter == null || string.IsNullOrWhiteSpace(filter.EntityIdentity))
            throw new ArgumentNullException(nameof(filter));

        await this.AuthenticateAsync();

        //var folder = await this._httpClient.GetFromJsonAsync<FileBrowserResourceDto>($"api/resources/{filter.EntityIdentity}");
        using var response = await this._httpClient.GetAsync($"api/resources/{filter.EntityIdentity}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return new List<NasDocumentDto>();

        response.EnsureSuccessStatusCode();
        var folder = await response.Content.ReadFromJsonAsync<FileBrowserResourceDto>();

        if (folder?.Items == null)
            return new List<NasDocumentDto>();

        return folder.Items
            .Where(x => !x.IsDir)
            .Select(x => new NasDocumentDto(
                entityType: x.Type,
                name: x.Name,
                dateUpdate: x.Modified.ToShortDateString(),
                size: x.Size.ToString(),
                extension: x.Extension
            ))
            .ToList();
    }

    public async Task<List<NasDocumentDto>> SearchByPendingAsync(NasFilterDto filter)
    {
        throw new NotImplementedException();
    }

    // TODO : cambiar a servicio de autenticacion del Nas.
    private async Task AuthenticateAsync()
    {
        // TODO : Mover a secrets.
        var credentials = new
        {
            username = "demo", //
            password = "demo12345678" //
        };

        using var response = await this._httpClient.PostAsJsonAsync("api/login", credentials);
        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadAsStringAsync();

        this._nasSessionContext.SetAuthToken(token);
        this._httpClient.DefaultRequestHeaders.Remove("X-Auth");
        this._httpClient.DefaultRequestHeaders.Add("X-Auth", token);
    }
}