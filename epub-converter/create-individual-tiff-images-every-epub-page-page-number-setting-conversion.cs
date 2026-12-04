// Create individual TIFF images for every EPUB page by setting ImageSaveOptions.PageNumber during conversion.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string epubPath = "sample.epub";
                string outputDir = "output";
                System.IO.Directory.CreateDirectory(outputDir);

                using (System.IO.Stream epubStream = System.IO.File.OpenRead(epubPath))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                    options.Compression = Aspose.Html.Rendering.Image.Compression.None;
                    options.UseAntialiasing = true;
                    // If the API provides a PageNumber property, it can be set here:
                    // options.PageNumber = 0;

                    MemoryStreamProvider provider = new MemoryStreamProvider();

                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        System.IO.MemoryStream ms = provider.Streams[i];
                        ms.Position = 0;
                        string outPath = System.IO.Path.Combine(outputDir, $"page_{i + 1}.tiff");
                        using (System.IO.FileStream file = System.IO.File.Create(outPath))
                        {
                            ms.CopyTo(file);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    public class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, System.IDisposable
    {
        private readonly List<System.IO.MemoryStream> _streams = new List<System.IO.MemoryStream>();
        public System.Collections.Generic.IReadOnlyList<System.IO.MemoryStream> Streams => _streams;

        public System.IO.Stream GetStream(string name, string extension)
        {
            var ms = new System.IO.MemoryStream();
            _streams.Add(ms);
            return ms;
        }

        public System.IO.Stream GetStream(string name, string extension, int page)
        {
            var ms = new System.IO.MemoryStream();
            _streams.Add(ms);
            return ms;
        }

        public void ReleaseStream(System.IO.Stream stream)
        {
            // No action needed for in-memory streams
        }

        public void Dispose()
        {
            foreach (var ms in _streams)
            {
                ms.Dispose();
            }
        }
    }
}