using System.Text.Json;

namespace PcInventory.Application.Common;

public sealed record ComputerCursor(DateTime CreatedAt, Guid Id)
{
    public string Encode()
    {
        var json = JsonSerializer.SerializeToUtf8Bytes(new CursorData(CreatedAt, Id));
        return Convert.ToBase64String(json);
    }

    public static ComputerCursor? Decode(string? encoded)
    {
        if (string.IsNullOrWhiteSpace(encoded))
            return null;

        try
        {
            var bytes = Convert.FromBase64String(encoded);
            var data = JsonSerializer.Deserialize<CursorData>(bytes);
            return data is null ? null : new ComputerCursor(data.c, data.i);
        }
        catch
        {
            return null;
        }
    }

    private sealed record CursorData(DateTime c, Guid i);
}
