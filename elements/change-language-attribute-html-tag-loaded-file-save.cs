// Change the language attribute of the html tag in a loaded HTML file and save as langChanged.html.

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.html";
            string outputPath = "langChanged.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(sourcePath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Get the <html> element(s) and set the lang attribute
            Aspose.Html.Collections.HTMLCollection htmlElements = document.GetElementsByTagName("html");
            foreach (Aspose.Html.Dom.Element element in htmlElements)
            {
                element.SetAttribute("lang", "fr");
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}