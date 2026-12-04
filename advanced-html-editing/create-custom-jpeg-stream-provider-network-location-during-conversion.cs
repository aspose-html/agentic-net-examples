// Create a custom ICreateStreamProvider that writes JPEG streams to a network location during conversion.

public class NetworkStreamProvider : Aspose.Html.IO.ICreateStreamProvider, System.IDisposable
{
    private readonly System.Collections.Generic.List<System.IO.MemoryStream> _streams = new System.Collections.Generic.List<System.IO.MemoryStream>();
    private readonly string _outputFolder;

    public NetworkStreamProvider(string outputFolder)
    {
        _outputFolder = outputFolder;
        System.IO.Directory.CreateDirectory(_outputFolder);
    }

    public System.IO.Stream GetStream(string name, string extension)
    {
        return GetStream(name, extension, 0);
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        var ms = new System.IO.MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        // No action needed
    }

    public void Dispose()
    {
        foreach (var ms in _streams)
        {
            ms.Dispose();
        }
    }

    public System.Collections.Generic.IReadOnlyList<System.IO.MemoryStream> Streams => _streams;
}

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string outputFolder = "NetworkOutput";

            if (!System.IO.File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><body><h1>Hello World</h1><p>This is a test.</p></body></html>";
                System.IO.File.WriteAllText(htmlPath, htmlContent);
            }

            using (var inputStream = System.IO.File.OpenRead(htmlPath))
            {
                var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank");
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                var provider = new NetworkStreamProvider(outputFolder);

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                int index = 1;
                foreach (var ms in provider.Streams)
                {
                    ms.Seek(0, System.IO.SeekOrigin.Begin);
                    string filePath = System.IO.Path.Combine(outputFolder, $"page_{index}.jpg");
                    using (var fileStream = System.IO.File.Create(filePath))
                    {
                        ms.CopyTo(fileStream);
                    }
                    index++;
                }

                provider.Dispose();
            }

            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}