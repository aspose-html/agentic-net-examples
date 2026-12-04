// Load source.html, select all #myId elements with QuerySelectorAll("#myId"), foreach element set attribute title to "Section", and save to title_myId_section.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "title_myId_section.html";

            // Create a minimal source file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string minimalHtml = "<html><body><div id=\"myId\">Content</div></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with id 'myId'
            var nodes = document.QuerySelectorAll("#myId");

            // Iterate and set the title attribute
            for (int i = 0; i < nodes.Length; i++)
            {
                Aspose.Html.HTMLElement element = nodes[i] as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.SetAttribute("title", "Section");
                }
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