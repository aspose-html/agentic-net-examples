// Integrate the extraction routine into an ASP.NET Core controller endpoint for on‑demand usage.

public sealed class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.docx";

            using (System.IO.Stream inputStream = System.IO.File.OpenRead(inputPath))
            {
                byte[] docxBytes = ConvertMhtmlToDocxBytes(inputStream);
                System.IO.File.WriteAllBytes(outputPath, docxBytes);
                System.Console.WriteLine("Conversion completed. Output saved to " + outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }

    private static byte[] ConvertMhtmlToDocxBytes(System.IO.Stream inputStream)
    {
        string tempDocxPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.Guid.NewGuid().ToString() + ".docx");
        Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
        Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, tempDocxPath);
        return System.IO.File.ReadAllBytes(tempDocxPath);
    }
}