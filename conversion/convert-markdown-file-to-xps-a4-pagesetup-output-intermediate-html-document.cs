// Convert a Markdown file to XPS specifying A4 page size via PageSetup and output the file through an intermediate HTMLDocument.

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown file.");
            }

            string savePath = "output.xps";

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure XPS rendering options with A4 page size
            Aspose.Html.Rendering.Xps.XpsRenderingOptions xpsOptions = new Aspose.Html.Rendering.Xps.XpsRenderingOptions();
            Aspose.Html.Drawing.Page a4Page = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.27),
                    Aspose.Html.Drawing.Length.FromInches(11.69)
                )
            );
            xpsOptions.PageSetup.AnyPage = a4Page;

            // Create XPS device and render
            Aspose.Html.Rendering.Xps.XpsDevice device = new Aspose.Html.Rendering.Xps.XpsDevice(xpsOptions, savePath);
            document.RenderTo(device);

            System.Console.WriteLine("Conversion completed: " + savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}