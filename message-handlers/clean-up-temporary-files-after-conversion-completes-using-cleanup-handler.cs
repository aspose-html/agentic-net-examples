// Clean up temporary files after conversion completes using a cleanup handler.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider
{
    public List<MemoryStream> streams = new List<MemoryStream>();
    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        streams.Add(ms);
        return ms;
    }
    public Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        streams.Add(ms);
        return ms;
    }
    public void ReleaseStream(Stream stream) { }
    public void Dispose()
    {
        foreach (var s in streams)
        {
            s.Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "TempInput";
            string outputFolder = "Output";
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            string sampleHtmlPath = Path.Combine(inputFolder, "sample.html");
            File.WriteAllText(sampleHtmlPath, "<html><body><h1>Hello World</h1></body></html>");

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".pdf");
                    var provider = new MemoryStreamProvider();
                    var options = new Aspose.Html.Saving.PdfSaveOptions();

                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                    MemoryStream resultStream = provider.streams[0];
                    resultStream.Position = 0;
                    using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        resultStream.CopyTo(fileStream);
                    }
                    provider.Dispose();
                }
            }

            // Cleanup temporary input files and folder
            Directory.Delete(inputFolder, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}