// Load a local HTML document, clone a navigation menu node deeply with CloneNode(true), append it to the body, and output the new menu's child count.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare a minimal HTML file with a navigation menu
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><nav id=\"menu\"><ul><li>Home</li><li>About</li></ul></nav></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Find the navigation menu element
                Aspose.Html.HTMLElement menu = document.QuerySelector("#menu") as Aspose.Html.HTMLElement;
                if (menu == null)
                {
                    Console.WriteLine("Navigation menu not found.");
                    return;
                }

                // Clone the menu node deeply
                Aspose.Html.Dom.Node clonedMenu = menu.CloneNode(true);

                // Append the cloned menu to the body
                document.Body.AppendChild(clonedMenu);

                // Output the child count of the cloned menu
                int childCount = clonedMenu.ChildNodes.Length;
                Console.WriteLine("Cloned menu child count: " + childCount);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}