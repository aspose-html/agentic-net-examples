// Load a local HTML document, create a text node containing JSON, append to a script tag, and export the script's content.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";

            // Create a minimal HTML file with a <script> tag if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><script></script></body></html>";
                System.IO.File.WriteAllText(inputPath, htmlContent);
            }

            // Load the local HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Retrieve the first <script> element
            Aspose.Html.Collections.HTMLCollection scriptCollection = document.GetElementsByTagName("script");
            if (scriptCollection.Length == 0)
                throw new Exception("No <script> element found in the document.");

            Aspose.Html.HTMLElement scriptElement = scriptCollection[0] as Aspose.Html.HTMLElement;
            if (scriptElement == null)
                throw new Exception("The retrieved node is not an HTMLElement.");

            // JSON string to be added as a text node
            string json = "{\"name\":\"John\",\"age\":30}";

            // Create a text node containing the JSON and append it to the script element
            Aspose.Html.Dom.Text jsonTextNode = document.CreateTextNode(json);
            scriptElement.AppendChild(jsonTextNode);

            // Export the script's content
            string scriptContent = scriptElement.TextContent;
            Console.WriteLine("Script content:");
            Console.WriteLine(scriptContent);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Error: " + ex.Message);
        }
    }
}