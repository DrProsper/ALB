using ALB.AppModel.Models.ClientModels;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace ALB.AppModel.Services.Clients;

internal static class DirectorySpreadsheet
{
    private const string SheetNamespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private const string InvalidCellCharacters = @"[\x00-\x08\x0B\x0C\x0E-\x1F\uFFFE\uFFFF]";
    private const string SpreadsheetContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    private const string Extension = ".xlsx";
    private static readonly int[] OrganizationWidths = [50, 50, 50];
    private static readonly int[] ContactWidths = [30, 30, 15, 15, 20, 60, 50];
    private const string ContactHeaderStyle = "1";
    private const string OrganizationHeaderStyle = "2";

    public static DirectoryFile Create(string name, string[] headers, IEnumerable<string?[]> rows, string? caption = null, bool organizationList = false, int? numericColumn = null)
    {
        using var buffer = new MemoryStream();
        using (var zip = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            WritePart(zip, "[Content_Types].xml", """
                <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
                  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
                  <Default Extension="xml" ContentType="application/xml"/>
                  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
                  <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
                  <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
                </Types>
                """);
            WritePart(zip, "_rels/.rels", """
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
                </Relationships>
                """);
            WritePart(zip, "xl/workbook.xml", """
                <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"
                          xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
                  <sheets><sheet name="ALB" sheetId="1" r:id="rId1"/></sheets>
                </workbook>
                """);
            WritePart(zip, "xl/_rels/workbook.xml.rels", """
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
                  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
                </Relationships>
                """);
            WritePart(zip, "xl/styles.xml", """
                <styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
                  <fonts count="3"><font><sz val="11"/><name val="Calibri"/></font><font><b/><sz val="10"/><name val="Calibri"/></font><font><b/><sz val="12"/><name val="Calibri"/></font></fonts>
                  <fills count="2"><fill><patternFill patternType="none"/></fill><fill><patternFill patternType="gray125"/></fill></fills>
                  <borders count="1"><border/></borders>
                  <cellStyleXfs count="1"><xf numFmtId="0" fontId="0" fillId="0" borderId="0"/></cellStyleXfs>
                  <cellXfs count="3">
                    <xf numFmtId="0" fontId="0" fillId="0" borderId="0" xfId="0"/>
                    <xf numFmtId="0" fontId="1" fillId="0" borderId="0" xfId="0" applyFont="1" applyAlignment="1"><alignment vertical="top" wrapText="1"/></xf>
                    <xf numFmtId="0" fontId="2" fillId="0" borderId="0" xfId="0" applyFont="1" applyAlignment="1"><alignment vertical="top" wrapText="1"/></xf>
                  </cellXfs>
                  <cellStyles count="1"><cellStyle name="Normal" xfId="0" builtinId="0"/></cellStyles>
                </styleSheet>
                """);
            using var sheet = zip.CreateEntry("xl/worksheets/sheet1.xml").Open();
            using var xml = XmlWriter.Create(sheet, new XmlWriterSettings { Encoding = new UTF8Encoding(false) });
            xml.WriteStartElement("worksheet", SheetNamespace);
            var widths = organizationList ? OrganizationWidths : ContactWidths;
            xml.WriteStartElement("cols", SheetNamespace);
            for (var index = 0; index < widths.Length; index++)
            {
                var column = XmlConvert.ToString(index + 1);
                xml.WriteStartElement("col", SheetNamespace);
                xml.WriteAttributeString("min", column);
                xml.WriteAttributeString("max", column);
                xml.WriteAttributeString("width", XmlConvert.ToString(widths[index]));
                xml.WriteAttributeString("customWidth", "1");
                xml.WriteEndElement();
            }
            xml.WriteEndElement();
            xml.WriteStartElement("sheetData", SheetNamespace);
            var headerStyle = organizationList ? OrganizationHeaderStyle : ContactHeaderStyle;
            if (caption is not null) WriteRow(xml, [caption], headerStyle);
            WriteRow(xml, headers, headerStyle);
            foreach (var row in rows) WriteRow(xml, row, numericColumn: numericColumn);
            xml.WriteEndElement();
            xml.WriteEndElement();
        }
        return new DirectoryFile(name + Extension, SpreadsheetContentType, buffer.ToArray());
    }

    private static void WritePart(ZipArchive zip, string path, string xml)
    {
        using var output = new StreamWriter(zip.CreateEntry(path).Open(), new UTF8Encoding(false));
        output.Write(xml);
    }

    private static void WriteRow(XmlWriter xml, string?[] values, string? style = null, int? numericColumn = null)
    {
        xml.WriteStartElement("row", SheetNamespace);
        if (style is not null)
        {
            xml.WriteAttributeString("ht", "20");
            xml.WriteAttributeString("customHeight", "1");
        }
        for (var index = 0; index < values.Length; index++)
        {
            var value = values[index];
            xml.WriteStartElement("c", SheetNamespace);
            if (index == numericColumn && double.TryParse(value, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out var number) && double.IsFinite(number))
            {
                xml.WriteElementString("v", SheetNamespace, XmlConvert.ToString(number));
                xml.WriteEndElement();
                continue;
            }
            if (style is not null) xml.WriteAttributeString("s", style);
            // Телефоны, коды и строки с '=' сохраняем текстом, чтобы Excel не менял их и не выполнял формулы.
            xml.WriteAttributeString("t", "inlineStr");
            xml.WriteStartElement("is", SheetNamespace);
            xml.WriteStartElement("t", SheetNamespace);
            xml.WriteAttributeString("xml", "space", null, "preserve");
            xml.WriteString(Regex.Replace(value ?? string.Empty, InvalidCellCharacters, string.Empty));
            xml.WriteEndElement();
            xml.WriteEndElement();
            xml.WriteEndElement();
        }
        xml.WriteEndElement();
    }
}
