// Load source.html, select all [type='text'] elements with QuerySelectorAll("[type='text']"), cast each match to HTMLElement and set Style.BackgroundColor to purple, and save to style_type_text_purple.html.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_type_text_purple.html";

            // Create a minimal source file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><input type='text' value='sample'/><input type='password'/></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with type='text'
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("[type='text']");

            // Set background color to purple for each matched element
            foreach (Aspose.Html.Dom.Node node in elements)
            {
                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)node;
                element.Style.BackgroundColor = "purple";
            }

            // Save the modified document
            document.Save(outputPath);

            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}