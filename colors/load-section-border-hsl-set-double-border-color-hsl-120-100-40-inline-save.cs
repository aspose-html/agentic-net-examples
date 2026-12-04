// Load section_border_hsl.html, set <section> border-style double and border-color hsl(120,100%,40%) inline, save section_border_hsl.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "section_border_hsl.html";

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <section> element
            var sections = document.GetElementsByTagName("section");
            if (sections.Length > 0)
            {
                var node = sections[0];
                var section = node as Aspose.Html.HTMLElement;
                if (section != null)
                {
                    // Set inline border style and color
                    section.Style.BorderStyle = "double";
                    section.Style.BorderColor = "hsl(120,100%,40%)";
                }
            }

            // Save the modified document (overwrites the original file)
            document.Save(inputPath);
            Console.WriteLine("Document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}