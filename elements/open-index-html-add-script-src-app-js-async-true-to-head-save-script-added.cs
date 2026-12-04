// Open index.html, add a script with src 'app.js' and async='true' to head, and save script_added.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "index.html";
            string outputPath = "script_added.html";

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello</p></body></html>");
            }

            // Configure to allow script handling (optional)
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            // Load the HTML document with the configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, config))
            {
                // Get the <head> element
                var headCollection = document.GetElementsByTagName("head");
                if (headCollection.Length == 0)
                {
                    throw new Exception("The document does not contain a <head> element.");
                }
                Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)headCollection[0];

                // Create a <script> element
                Aspose.Html.Dom.Element scriptElement = document.CreateElement("script");
                Aspose.Html.HTMLElement script = (Aspose.Html.HTMLElement)scriptElement;
                script.SetAttribute("src", "app.js");
                script.SetAttribute("async", "true");

                // Append the script to the head
                head.AppendChild(script);

                // Save the modified document
                document.Save(outputPath);
            }

            Console.WriteLine("Script element added and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}