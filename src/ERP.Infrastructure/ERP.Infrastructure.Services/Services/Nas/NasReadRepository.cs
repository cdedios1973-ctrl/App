using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

using ERP.Application.Modules.Nas;
using ERP.Application.Modules.Nas.Repository;
using ERP.Application.Modules.Nas.Service;
using ERP.Domain.Entity.AppConfig;
using ERP.Domain.Interfaces.Authentication;
using ERP.Infrastructure.Services.Nas.Models;

namespace ERP.Infrastructure.Services.Nas;

public class NasReadRepository : INasReadRepository
{
    private readonly INasConfig _nasConfig;
    private readonly INasSessionContext _nasSessionContext;
    private readonly INasLoginService _nasLoginService;
    private readonly HttpClient _httpClient;
   
    public NasReadRepository(HttpClient httpClient, 
        INasConfig nasConfig,
        INasSessionContext nasSessionContext, 
        INasLoginService nasLoginService)
    {
        this._nasConfig = nasConfig ?? throw new ArgumentNullException(nameof(nasConfig));
        this._nasLoginService = nasLoginService ?? throw new ArgumentNullException(nameof(nasLoginService));
        this._nasSessionContext = nasSessionContext ?? throw new ArgumentNullException(nameof(nasSessionContext));
        this._httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<List<NasDocumentDto>> SearchByEntityIdentityAsync(NasFilterDto filter)
    {
        if(string.IsNullOrWhiteSpace(filter.EntityType))
            throw new ArgumentNullException(nameof(filter.EntityType));

        if (string.IsNullOrWhiteSpace(_nasSessionContext.GetAuthToken()))
            await _nasLoginService.AuthenticateNasAsync();

        // TODO : ya tengo las rutas en al config.json
        string? token = this._nasSessionContext.GetAuthToken();
        string? baseUri = this._nasConfig.NasConfiguration?.NasHttpAddress!.TrimEnd('/');
        string url = $"{baseUri}/api/resources/Repository/{filter.EntityType}/{filter.EntityIdentity}";

        using var request = new HttpRequestMessage(HttpMethod.Get, url);

        request.Headers.Add("X-Auth", token);

        using var response = await this._httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var fbResponse = await response.Content.ReadFromJsonAsync(NasJsonContext.Default.FileBrowserDirectoryResponse);

        var result = new List<NasDocumentDto>();

        if (fbResponse?.Items == null)
            return result;

        foreach (var item in fbResponse.Items)
        {
            if (!item.IsDir)
            {
                result.Add(new NasDocumentDto(entityType: filter.EntityIdentity,
                name: item.Name,
                dateUpdate: item.Modified.ToShortDateString(),
                size: item.Size,
                extension: item.Extension));
            }
        }

        return result;

    }

    public async Task<List<NasDocumentDto>> SearchByPendingAsync(NasFilterDto filter)
    {
        throw new NotImplementedException();
    }
}