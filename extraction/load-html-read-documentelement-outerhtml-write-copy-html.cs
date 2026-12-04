// Load an HTML file, read DocumentElement.OuterHTML, and write it to a new HTML file copy.html.

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "copy.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, Aspose!</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Read the outer HTML of the document element
            System.String html = document.DocumentElement.OuterHTML;

            // Write the HTML content to a new file
            System.IO.File.WriteAllText(outputPath, html);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}