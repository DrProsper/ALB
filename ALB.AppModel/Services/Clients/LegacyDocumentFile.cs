using System.Buffers.Binary;
using System.Text;
using ALB.AppModel.Models.ClientModels;

namespace ALB.AppModel.Services.Clients;

internal static class LegacyDocumentFile
{
    private const int DirectoryEntrySize = 128;
    private const int HeaderFatEntries = 109;
    private const string PdfStream = "Contents";
    private static readonly byte[] CompoundSignature = [0xD0,0xCF,0x11,0xE0,0xA1,0xB1,0x1A,0xE1];

    internal static DirectoryFile Unwrap(DirectoryFile original)
    {
        var bytes = original.Content.AsSpan();
        if (bytes.Length < 64 || bytes[0] != 0x15 || bytes[1] != 0x1c) return original;
        var header = bytes[..Math.Min(bytes.Length,512)];
        var start = header.IndexOf(CompoundSignature);
        if (start >= 0)
        {
            var pdf = ReadPdf(bytes[start..]);
            if (pdf is not null) return new(Path.ChangeExtension(original.Name, ".pdf"), "application/pdf", pdf);
        }
        else
        {
            var bmp = header.IndexOf("BM"u8);
            if (bmp >= 0 && bmp + 14 < bytes.Length)
            {
                var size = BinaryPrimitives.ReadInt32LittleEndian(bytes[(bmp + 2)..]);
                if (size >= 14 && size <= bytes.Length - bmp)
                    return new(Path.ChangeExtension(original.Name, ".bmp"), "image/bmp", bytes.Slice(bmp,size).ToArray());
            }
        }
        return original;
    }

    // Поток PDF в контейнере Foxit может быть фрагментирован. Собираем его по FAT.
    private static byte[]? ReadPdf(ReadOnlySpan<byte> file)
    {
        if (file.Length < 512) return null;
        var shift = BinaryPrimitives.ReadUInt16LittleEndian(file[30..]);
        if (shift is not (9 or 12)) return null;
        var sectorSize = 1 << shift;
        var sectors = file.Length / sectorSize - 1;
        var count = BinaryPrimitives.ReadInt32LittleEndian(file[44..]);
        if (count < 1 || count > HeaderFatEntries || count > sectors) return null;
        var fat = new int[count * sectorSize / sizeof(int)];
        for (var i = 0; i < count; i++)
        {
            var sector = BinaryPrimitives.ReadInt32LittleEndian(file[(76 + i * sizeof(int))..]);
            if ((uint)sector >= sectors) return null;
            var block = file.Slice((sector + 1) * sectorSize,sectorSize);
            for (var j = 0; j < block.Length; j += sizeof(int))
                fat[(i * sectorSize + j) / sizeof(int)] = BinaryPrimitives.ReadInt32LittleEndian(block[j..]);
        }
        var dir = BinaryPrimitives.ReadInt32LittleEndian(file[48..]);
        var visited = new HashSet<int>();
        while ((uint)dir < sectors && (uint)dir < fat.Length && visited.Add(dir))
        {
            var directory = file.Slice((dir + 1) * sectorSize,sectorSize);
            for (var pos = 0; pos < directory.Length; pos += DirectoryEntrySize)
            {
                var entry = directory.Slice(pos,DirectoryEntrySize);
                var length = BinaryPrimitives.ReadUInt16LittleEndian(entry[64..]);
                if (entry[66] != 2 || length < 2 || length > 64 ||
                    !string.Equals(Encoding.Unicode.GetString(entry[..(length - 2)]),PdfStream,StringComparison.OrdinalIgnoreCase)) continue;
                var size = BinaryPrimitives.ReadInt64LittleEndian(entry[120..]);
                if (size < 4096 || size > file.Length) return null;
                var data = new byte[(int)size];
                var sector = BinaryPrimitives.ReadInt32LittleEndian(entry[116..]);
                var chain = new HashSet<int>();
                for (var offset = 0; offset < data.Length; offset += sectorSize)
                {
                    if ((uint)sector >= sectors || (uint)sector >= fat.Length || !chain.Add(sector)) return null;
                    file.Slice((sector + 1) * sectorSize,Math.Min(sectorSize,data.Length-offset)).CopyTo(data.AsSpan(offset));
                    sector = fat[sector];
                }
                var content = data.AsSpan();
                if (content.StartsWith("%PDF-"u8)) return data;
                if (content.StartsWith("%DocumentOle:"u8))
                {
                    // Foxit добавлял служебную строку с путём исходного файла перед заголовком PDF.
                    var header = content.IndexOf("%PDF-"u8);
                    var eof = content.LastIndexOf("%%EOF"u8);
                    if (header >= 0 && eof > header)
                    {
                        var end = eof + "%%EOF"u8.Length;
                        while (end < content.Length && content[end] is 10 or 13 or 32) end++;
                        return content[header..end].ToArray();
                    }
                }
                return null;
            }
            dir = fat[dir];
        }
        return null;
    }
}
