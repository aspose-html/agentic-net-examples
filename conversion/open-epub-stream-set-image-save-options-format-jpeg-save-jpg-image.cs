// Open an EPUB stream, set ImageSaveOptions.Format to ImageFormat.Jpeg, and save the resulting JPG image.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            if (!System.IO.File.Exists(epubPath))
            {
                // Create a minimal empty EPUB file if it does not exist.
                System.IO.File.WriteAllBytes(epubPath, new byte[0]);
            }

            using (System.IO.Stream epubStream = System.IO.File.OpenRead(epubPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                var provider = new MemoryStreamProvider();

                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                int index = 0;
                foreach (var ms in provider.Streams)
                {
                    ms.Position = 0;
                    string outputPath = $"page_{index}.jpg";
                    using (System.IO.FileStream fileStream = new System.IO.FileStream(outputPath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
                    {
                        ms.CopyTo(fileStream);
                    }
                    index++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

public class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider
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
        var ms = new System.IO.MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        // No action needed; streams are retained for later use.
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