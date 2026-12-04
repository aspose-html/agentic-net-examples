// Load a local HTML document, clone a sidebar node deeply, append it to the body, and write the sidebar's HTML to a file.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string sidebarOutputPath = "sidebar.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"sidebar\"><p>Sidebar content</p></div><div id=\"content\"><p>Main content</p></div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the sidebar element (by id)
            Aspose.Html.HTMLElement sidebar = document.QuerySelector("#sidebar") as Aspose.Html.HTMLElement;
            if (sidebar == null)
            {
                Console.WriteLine("Sidebar element not found.");
                return;
            }

            // Clone the sidebar node deeply
            Aspose.Html.Dom.Node clonedNode = sidebar.CloneNode(true);
            Aspose.Html.HTMLElement clonedSidebar = clonedNode as Aspose.Html.HTMLElement;

            // Append the cloned sidebar to the body
            Aspose.Html.HTMLElement body = document.Body;
            body.AppendChild(clonedSidebar);

            // Save the modified document (optional)
            document.Save("modified.html");

            // Write the sidebar's HTML to a separate file
            string sidebarHtml = sidebar.OuterHTML;
            File.WriteAllText(sidebarOutputPath, sidebarHtml);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}