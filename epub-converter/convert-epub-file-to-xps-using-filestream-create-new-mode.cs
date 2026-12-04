// Convert an EPUB file to XPS by writing the output using FileStream with create‑new mode.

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
            string outputPath = "output.xps";
            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, provider);
                if (provider.Streams.Count > 0)
                {
                    System.IO.MemoryStream resultStream = provider.Streams[0];
                    resultStream.Position = 0;
                    using (System.IO.FileStream fileStream = new System.IO.FileStream(outputPath, System.IO.FileMode.CreateNew, System.IO.FileAccess.Write))
                    {
                        resultStream.CopyTo(fileStream);
                    }
                }
                else
                {
                    System.Console.WriteLine("No output stream was generated.");
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Conversion failed: " + ex.Message);
        }
    }
}