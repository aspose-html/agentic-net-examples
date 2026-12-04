// Open page.html, add a search input with placeholder to body, and save search_input.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "search_input.html";

            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Collections.HTMLCollection bodies = doc.GetElementsByTagName("body");
                if (bodies.Length > 0)
                {
                    Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodies[0];

                    Aspose.Html.HTMLInputElement input = (Aspose.Html.HTMLInputElement)doc.CreateElement("input");
                    input.SetAttribute("type", "search");
                    input.SetAttribute("placeholder", "Search...");

                    body.AppendChild(input);

                    Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                    options.SerializeInputValue = true;

                    doc.Save(outputPath, options);
                }
                else
                {
                    Console.WriteLine("No <body> element found in the source document.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}