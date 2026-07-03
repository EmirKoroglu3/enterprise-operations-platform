using System.Text;
using EOP.Application.Analytics.Models;
using EOP.Domain.Analytics.Enums;

namespace EOP.Infrastructure.Analytics;

internal static class AnalyticsExportService
{
    public static AnalyticsExportResultDto Export(string title, IReadOnlyList<(string Label, string Value)> rows, AnalyticsExportFormat format)
    {
        return format switch
        {
            AnalyticsExportFormat.Csv => ExportCsv(title, rows),
            AnalyticsExportFormat.Excel => ExportExcel(title, rows),
            AnalyticsExportFormat.Pdf => ExportPdf(title, rows),
            _ => ExportCsv(title, rows)
        };
    }

    private static AnalyticsExportResultDto ExportCsv(string title, IReadOnlyList<(string Label, string Value)> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine($"# {title}");
        builder.AppendLine("Label,Value");
        foreach (var (label, value) in rows)
        {
            builder.AppendLine($"\"{EscapeCsv(label)}\",\"{EscapeCsv(value)}\"");
        }

        var fileName = $"{SanitizeFileName(title)}.csv";
        return new AnalyticsExportResultDto(Encoding.UTF8.GetBytes(builder.ToString()), fileName, "text/csv");
    }

    private static AnalyticsExportResultDto ExportExcel(string title, IReadOnlyList<(string Label, string Value)> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Label\tValue");
        foreach (var (label, value) in rows)
        {
            builder.AppendLine($"{label}\t{value}");
        }

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(builder.ToString())).ToArray();
        return new AnalyticsExportResultDto(bytes, $"{SanitizeFileName(title)}.xls", "application/vnd.ms-excel");
    }

    private static AnalyticsExportResultDto ExportPdf(string title, IReadOnlyList<(string Label, string Value)> rows)
    {
        var content = new StringBuilder();
        content.AppendLine(title);
        content.AppendLine(new string('-', title.Length));
        foreach (var (label, value) in rows)
        {
            content.AppendLine($"{label}: {value}");
        }

        var pdf = MinimalPdfGenerator.Generate(content.ToString());
        return new AnalyticsExportResultDto(pdf, $"{SanitizeFileName(title)}.pdf", "application/pdf");
    }

    private static string EscapeCsv(string value) => value.Replace("\"", "\"\"", StringComparison.Ordinal);

    private static string SanitizeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        return string.Concat(name.Select(c => invalid.Contains(c) ? '_' : c)).Trim();
    }
}

internal static class MinimalPdfGenerator
{
    public static byte[] Generate(string text)
    {
        var escaped = text.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("(", "\\(", StringComparison.Ordinal).Replace(")", "\\)", StringComparison.Ordinal);
        var lines = escaped.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var contentStream = new StringBuilder();
        contentStream.AppendLine("BT");
        contentStream.AppendLine("/F1 10 Tf");
        var y = 750;
        foreach (var line in lines.Take(60))
        {
            contentStream.AppendLine($"50 {y} Td");
            contentStream.AppendLine($"({line}) Tj");
            contentStream.AppendLine("0 -14 Td");
            y -= 14;
        }

        contentStream.AppendLine("ET");
        var stream = contentStream.ToString();
        var streamBytes = Encoding.ASCII.GetBytes(stream);

        var pdf = new StringBuilder();
        pdf.AppendLine("%PDF-1.4");
        pdf.AppendLine("1 0 obj << /Type /Catalog /Pages 2 0 R >> endobj");
        pdf.AppendLine("2 0 obj << /Type /Pages /Kids [3 0 R] /Count 1 >> endobj");
        pdf.AppendLine("3 0 obj << /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >> endobj");
        pdf.AppendLine($"4 0 obj << /Length {streamBytes.Length} >> stream");
        pdf.Append(stream);
        pdf.AppendLine("endstream endobj");
        pdf.AppendLine("5 0 obj << /Type /Font /Subtype /Type1 /BaseFont /Helvetica >> endobj");
        pdf.AppendLine("xref");
        pdf.AppendLine("0 6");
        pdf.AppendLine("0000000000 65535 f ");
        pdf.AppendLine("trailer << /Size 6 /Root 1 0 R >>");
        pdf.AppendLine("startxref");
        pdf.AppendLine("0");
        pdf.AppendLine("%%EOF");
        return Encoding.ASCII.GetBytes(pdf.ToString());
    }
}
