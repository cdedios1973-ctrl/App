using System;
using System.Collections.Generic;

namespace ERP.Infrastructure.Services.Nas;

public sealed class FileBrowserResourceDto
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public bool IsDir { get; set; }
    public List<FileBrowserItemDto> Items { get; set; } = new();
}

public sealed class FileBrowserItemDto
{
    public string Name { get; set; } = string.Empty;
    public long Size { get; set; }
    public string Extension { get; set; } = string.Empty;
    public DateTime Modified { get; set; }
    public bool IsDir { get; set; }
    public string Path { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // ej. "pdf", "image", "text"
}
