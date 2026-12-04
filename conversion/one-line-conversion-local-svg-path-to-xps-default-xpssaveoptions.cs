// Perform a one-line conversion from a supplied local SVG path to XPS with default XpsSaveOptions.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            System.String sourcePath = "input.svg";
            System.String outputPath = "output.xps";
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);
            System.Console.WriteLine("SVG converted to XPS successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}