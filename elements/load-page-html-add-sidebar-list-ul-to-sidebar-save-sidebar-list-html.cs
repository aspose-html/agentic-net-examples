// Load page.html, add a sidebar-list ul to sidebar, and save sidebar_list.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "sidebar_list.html";

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"sidebar\"></div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the sidebar element (by id)
            var sidebar = document.GetElementById("sidebar") as Aspose.Html.HTMLElement;

            // Create a new <ul> element
            var ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");

            // Optionally add sample list items
            var li1 = (Aspose.Html.HTMLElement)document.CreateElement("li");
            li1.AppendChild(document.CreateTextNode("Item 1"));
            ul.AppendChild(li1);

            var li2 = (Aspose.Html.HTMLElement)document.CreateElement("li");
            li2.AppendChild(document.CreateTextNode("Item 2"));
            ul.AppendChild(li2);

            // Append the <ul> to the sidebar or to the body if sidebar not found
            if (sidebar != null)
                sidebar.AppendChild(ul);
            else
                document.Body.AppendChild(ul);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}