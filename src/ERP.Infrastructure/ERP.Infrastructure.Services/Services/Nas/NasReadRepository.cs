using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

using ERP.Application.Modules.Nas;
using ERP.Application.Modules.Nas.Repository;
using ERP.Application.Modules.Nas.Service;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Infrastructure.Services.Nas;

public class NasReadRepository : INasReadRepository
{
    private readonly INasSessionContext _nasSessionContext;
    private readonly INasLoginService _nasLoginService;
    private readonly HttpClient _httpClient;
   
    public NasReadRepository(INasLoginService nasLoginService, INasSessionContext nasSessionContext, HttpClient httpClient) // TODO : Interfaz
    {
        this._nasLoginService = nasLoginService ?? throw new ArgumentNullException(nameof(nasLoginService));
        this._nasSessionContext = nasSessionContext ?? throw new ArgumentNullException(nameof(nasSessionContext));
        this._httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<List<NasDocumentDto>> SearchByEntityIdentityAsync(NasFilterDto filter)
    {
        this._nasSessionContext.EnsureReadAccess();

        if (filter == null || string.IsNullOrWhiteSpace(filter.EntityIdentity))
            throw new ArgumentNullException(nameof(filter));

        await this._nasLoginService.AuthenticateNasAsync();

        //var folder = await this._httpClient.GetFromJsonAsync<FileBrowserResourceDto>($"api/resources/{filter.EntityIdentity}");
        using var response = await this._httpClient.GetAsync($"api/resources/{filter.EntityIdentity}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return new List<NasDocumentDto>();

        response.EnsureSuccessStatusCode();

        // TODO : Revisar para AOT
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
}