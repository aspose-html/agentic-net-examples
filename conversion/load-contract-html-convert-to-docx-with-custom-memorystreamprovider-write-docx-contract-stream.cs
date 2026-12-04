// Load contract.html using HTMLDocument, convert to DOCX using DocSaveOptions with custom MemoryStreamProvider, then write docx_contract_stream.docx.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        MemoryStream ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        MemoryStream ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (MemoryStream s in Streams)
        {
            s.Dispose();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "contract.html";
            string outputPath = "docx_contract_stream.docx";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Contract</title></head><body><h1>Sample Contract</h1><p>This is a sample contract.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            HTMLDocument document = new HTMLDocument(inputPath);

            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                DocSaveOptions options = new DocSaveOptions();
                options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                if (provider.Streams.Count > 0)
                {
                    MemoryStream docxStream = provider.Streams[0];
                    docxStream.Position = 0;
                    using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        docxStream.CopyTo(fileStream);
                    }
                    System.Console.WriteLine("DOCX file saved to: " + outputPath);
                }
                else
                {
                    System.Console.WriteLine("No output stream was generated.");
                }
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}