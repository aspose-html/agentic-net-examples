// Using a supplied local SVG document, use a custom stream provider to write XPS output to a MemoryStream and then save the file.

namespace Example
{
    class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, System.IDisposable
    {
        private readonly System.Collections.Generic.List<System.IO.MemoryStream> _streams = new System.Collections.Generic.List<System.IO.MemoryStream>();
        public System.Collections.Generic.IReadOnlyList<System.IO.MemoryStream> Streams => _streams;
        public System.IO.Stream GetStream(string name, string extension)
        {
            var ms = new System.IO.MemoryStream();
            _streams.Add(ms);
            return ms;
        }
        public System.IO.Stream GetStream(string name, string extension, int page)
        {
            return GetStream(name, extension);
        }
        public void ReleaseStream(System.IO.Stream stream)
        {
            stream.Flush();
        }
        public void Dispose()
        {
            foreach (var ms in _streams)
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
                string svgPath = "sample.svg";
                if (!System.IO.File.Exists(svgPath))
                {
                    string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                    System.IO.File.WriteAllText(svgPath, svgContent);
                }

                string outputPath = "output.xps";

                var options = new Aspose.Html.Saving.XpsSaveOptions();

                using (var provider = new MemoryStreamProvider())
                {
                    Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, provider);
                    if (provider.Streams.Count > 0)
                    {
                        var xpsStream = provider.Streams[0];
                        xpsStream.Position = 0;
                        using (var fileStream = new System.IO.FileStream(outputPath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
                        {
                            xpsStream.CopyTo(fileStream);
                        }
                    }
                }

                System.Console.WriteLine("XPS file saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}