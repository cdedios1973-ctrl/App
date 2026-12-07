using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ERP.Infrastructure.Services.Nas.Models;

public sealed record NasLoginRequest(
    [property: JsonPropertyName("username")] string Username,
    [property: JsonPropertyName("password")] string Password
);

public sealed record FileBrowserDirectoryResponse(
    [property: JsonPropertyName("items")] List<FileBrowserItemDto>? Items,
    [property: JsonPropertyName("path")] string? Path,
    [property: JsonPropertyName("isDir")] bool IsDir
);

public sealed record FileBrowserItemDto(
    [property: JsonPropertyName("path")] string Path,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("size")] long Size,
    [property: JsonPropertyName("extension")] string Extension,
    [property: JsonPropertyName("modified")] DateTime Modified,
    [property: JsonPropertyName("isDir")] bool IsDir
);

[JsonSerializable(typeof(NasLoginRequest))]
[JsonSerializable(typeof(FileBrowserDirectoryResponse))]
internal partial class NasJsonContext : JsonSerializerContext
{
}