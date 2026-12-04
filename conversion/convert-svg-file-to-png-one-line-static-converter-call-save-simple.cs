// Convert an SVG file to PNG using one-line static Converter call, save as simple.png.

public class Program
{
    public static void Main()
    {
        try
        {
            string sourcePath = "sample.svg";
            string outputPath = "simple.png";

            if (!System.IO.File.Exists(sourcePath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(sourcePath, svgContent);
            }

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();

            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            System.Console.WriteLine("SVG converted to PNG successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}