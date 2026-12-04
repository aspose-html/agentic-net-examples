// Wrap the entire batch conversion loop in a try‑catch block to capture and log any unexpected errors.

using System;

public class CustomStreamProvider : Aspose.Html.IO.ICreateStreamProvider, System.IDisposable
{
    public System.Collections.Generic.List<System.IO.MemoryStream> Streams { get; } = new System.Collections.Generic.List<System.IO.MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        System.IO.MemoryStream ms = new System.IO.MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        System.IO.MemoryStream ms = new System.IO.MemoryStream();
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
        foreach (System.IO.MemoryStream ms in Streams)
        {
            ms.Dispose();
        }
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            string inputDir = "input";
            string outputDir = "output";
            System.IO.Directory.CreateDirectory(outputDir);
            string[] files = System.IO.Directory.GetFiles(inputDir, "*.epub");

            foreach (string inputPath in files)
            {
                try
                {
                    using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
                    {
                        CustomStreamProvider streamProvider = new CustomStreamProvider();
                        Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                        Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, streamProvider);
                        System.IO.MemoryStream resultStream = streamProvider.Streams[0];
                        resultStream.Position = 0;
                        string outputPath = System.IO.Path.Combine(outputDir, System.IO.Path.GetFileNameWithoutExtension(inputPath) + ".xps");
                        using (System.IO.Stream output = System.IO.File.Create(outputPath))
                        {
                            resultStream.CopyTo(output);
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    System.Console.WriteLine("Failed to convert " + System.IO.Path.GetFileName(inputPath) + ": " + ex.Message);
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Unexpected error: " + ex.Message);
        }
    }
}