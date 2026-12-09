using ALB.AppModel.Models.ClientModels;
using Microsoft.JSInterop;

namespace ALB.Services;

internal static class DirectoryBrowserFile
{
    internal const string ModulePath = "./js/clientDirectory.js";

    public static async Task DownloadAsync(IJSRuntime js, DirectoryFile file)
    {
        await using var module = await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
        using var content = new DotNetStreamReference(new MemoryStream(file.Content, writable: false));
        await module.InvokeVoidAsync("download", file.Name, file.ContentType, content);
    }
}
