using System.Text.Json;
using System.Text.Json.Serialization;

namespace ALB.Components.Clients;

internal static class DirectoryDraftState
{
    private static readonly JsonSerializerOptions Options = new() { ReferenceHandler = ReferenceHandler.IgnoreCycles };

    public static string Capture<T>(T draft) => JsonSerializer.Serialize(draft, Options);
}
