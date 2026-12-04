// Convert EPUB to XPS using default options but store output in a custom MemoryStreamProvider, then persist to DiskDefaultXps.xps.

namespace Example
{
    class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, System.IDisposable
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

    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.epub";
                string outputPath = "DiskDefaultXps.xps";

                if (!System.IO.File.Exists(inputPath))
                {
                    System.IO.File.WriteAllBytes(inputPath, new byte[0]);
                }

                using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, provider);

                    if (provider.Streams.Count > 0)
                    {
                        System.IO.MemoryStream resultStream = provider.Streams[0];
                        resultStream.Position = 0;
                        using (System.IO.FileStream fileStream = new System.IO.FileStream(outputPath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
                        {
                            resultStream.CopyTo(fileStream);
                        }
                    }
                }

                System.Console.WriteLine("EPUB converted to XPS successfully.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}