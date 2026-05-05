using appWPF.Models;
using System.IO;
using System.Text;

namespace appWPF.Services;

public class PdfService
{
    public void ExportSalarie(Salarie salarie, string filePath)
    {
        var text = new StringBuilder()
            .AppendLine("Fiche salarie")
            .AppendLine($"Nom : {salarie.NomComplet}")
            .AppendLine($"Email : {salarie.Email}")
            .AppendLine($"Telephone : {salarie.Telephone}")
            .AppendLine($"Fonction : {salarie.Fonction}")
            .AppendLine($"Service : {salarie.Service?.Nom}")
            .AppendLine($"Site : {salarie.Site?.Nom} - {salarie.Site?.Ville}")
            .ToString();

        File.WriteAllBytes(filePath, CreateSimplePdf(text));
    }

    private static byte[] CreateSimplePdf(string text)
    {
        var escapedLines = text
            .Replace("\\", "\\\\")
            .Replace("(", "\\(")
            .Replace(")", "\\)")
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        var content = new StringBuilder()
            .AppendLine("BT")
            .AppendLine("/F1 12 Tf")
            .AppendLine("50 780 Td");

        foreach (var line in escapedLines)
        {
            content.AppendLine($"({line}) Tj");
            content.AppendLine("0 -18 Td");
        }

        content.AppendLine("ET");

        var stream = content.ToString();
        var objects = new[]
        {
            "<< /Type /Catalog /Pages 2 0 R >>",
            "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
            "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>",
            $"<< /Length {Encoding.ASCII.GetByteCount(stream)} >>\nstream\n{stream}endstream"
        };

        using var memory = new MemoryStream();
        using var writer = new StreamWriter(memory, Encoding.ASCII, leaveOpen: true);
        var offsets = new List<long> { 0 };

        writer.WriteLine("%PDF-1.4");
        writer.Flush();

        for (var i = 0; i < objects.Length; i++)
        {
            offsets.Add(memory.Position);
            writer.WriteLine($"{i + 1} 0 obj");
            writer.WriteLine(objects[i]);
            writer.WriteLine("endobj");
            writer.Flush();
        }

        var xrefPosition = memory.Position;
        writer.WriteLine("xref");
        writer.WriteLine($"0 {objects.Length + 1}");
        writer.WriteLine("0000000000 65535 f ");

        foreach (var offset in offsets.Skip(1))
        {
            writer.WriteLine($"{offset:0000000000} 00000 n ");
        }

        writer.WriteLine("trailer");
        writer.WriteLine($"<< /Size {objects.Length + 1} /Root 1 0 R >>");
        writer.WriteLine("startxref");
        writer.WriteLine(xrefPosition);
        writer.WriteLine("%%EOF");
        writer.Flush();

        return memory.ToArray();
    }
}
