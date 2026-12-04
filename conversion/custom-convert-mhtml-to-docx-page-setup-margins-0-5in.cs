// Use custom MemoryStreamProvider to convert MHTML to DOCX with PageSetup margins 0.5 in and write to "margins.docx".

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public IReadOnlyList<MemoryStream> Streams => _streams;

    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed; streams are kept for later use.
    }

    public void Dispose()
    {
        foreach (var ms in _streams)
        {
            ms.Dispose();
        }
        _streams.Clear();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample MHTML input file
            string inputPath = "sample.mhtml";
            if (!File.Exists(inputPath))
            {
                string sampleMhtml = "From: <test@example.com>\r\nSubject: Sample MHTML\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n------=_NextPart_000_0000\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><p>Hello, World!</p></body></html>\r\n------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, sampleMhtml);
            }

            using (FileStream inputStream = File.OpenRead(inputPath))
            {
                // Set up DOCX save options with 0.5 inch margins
                var options = new Aspose.Html.Saving.DocSaveOptions();
                var size = new Aspose.Html.Drawing.Size(0, 0);
                var margin = new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromInches(0.5));
                var page = new Aspose.Html.Drawing.Page(size, margin);
                options.PageSetup.AnyPage = page;

                // Create custom memory stream provider
                using (var provider = new MemoryStreamProvider())
                {
                    // Convert MHTML to DOCX in memory
                    Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, provider);

                    // Retrieve the generated DOCX stream
                    if (provider.Streams.Count > 0)
                    {
                        MemoryStream docxStream = provider.Streams[0] as MemoryStream;
                        docxStream.Seek(0, SeekOrigin.Begin);
                        string outputPath = "margins.docx";
                        using (FileStream fileStream = File.Create(outputPath))
                        {
                            docxStream.CopyTo(fileStream);
                        }
                        Console.WriteLine($"Conversion completed. Output saved to '{outputPath}'.");
                    }
                    else
                    {
                        Console.WriteLine("No output stream was generated.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}