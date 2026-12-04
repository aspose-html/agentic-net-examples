// Convert an EPUB file to PDF and return the result as a MemoryStream.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "sample.epub";
                if (!System.IO.File.Exists(inputPath))
                {
                    System.Console.WriteLine($"Input file not found: {inputPath}");
                    return;
                }

                using (System.IO.Stream epubStream = System.IO.File.OpenRead(inputPath))
                {
                    var options = new Aspose.Html.Saving.PdfSaveOptions();
                    using (CustomStreamProvider provider = new CustomStreamProvider())
                    {
                        Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);
                        System.IO.MemoryStream pdfStream = provider.Streams[0];
                        pdfStream.Position = 0;

                        string outputPath = "output.pdf";
                        using (System.IO.FileStream fileStream = new System.IO.FileStream(outputPath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
                        {
                            pdfStream.CopyTo(fileStream);
                        }

                        System.Console.WriteLine($"Conversion succeeded. PDF saved to {outputPath}. Size: {pdfStream.Length} bytes.");
                        // pdfStream contains the PDF data as a MemoryStream
                    }
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    class CustomStreamProvider : Aspose.Html.IO.ICreateStreamProvider, System.IDisposable
    {
        public System.Collections.Generic.List<System.IO.MemoryStream> Streams { get; } = new System.Collections.Generic.List<System.IO.MemoryStream>();

        public System.IO.Stream GetStream(string name, string extension)
        {
            var ms = new System.IO.MemoryStream();
            Streams.Add(ms);
            return ms;
        }

        public System.IO.Stream GetStream(string name, string extension, int page)
        {
            var ms = new System.IO.MemoryStream();
            Streams.Add(ms);
            return ms;
        }

        public void ReleaseStream(System.IO.Stream stream)
        {
            if (stream != null)
            {
                stream.Flush();
            }
        }

        public void Dispose()
        {
            foreach (var ms in Streams)
            {
                ms.Dispose();
            }
        }
    }
}