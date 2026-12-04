// Use QuerySelector to obtain the first matching div, set its style attribute, and save changes.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Sample HTML content
                string html = "<!DOCTYPE html><html><head><title>Test</title></head><body><div id=\"myDiv\">Hello World</div></body></html>";

                // Load the HTML document from the string (using a dummy base URI)
                var document = new Aspose.Html.HTMLDocument(html, "about:blank");

                // Obtain the first matching <div> element
                Aspose.Html.Dom.Element element = document.QuerySelector("div");
                if (element != null)
                {
                    // Set the style attribute
                    element.SetAttribute("style", "color:rgb(50,150,200); background-color:#e1f0fe;");
                }

                // Save the modified document to a file
                string outputPath = "output.html";
                document.Save(outputPath);
                System.Console.WriteLine("Document saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}