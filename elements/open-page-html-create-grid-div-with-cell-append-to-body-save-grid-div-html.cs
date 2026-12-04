// Open page.html, create a grid div with a cell child, append to body, and save grid_div.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "page.html";
            string outputPath = "grid_div.html";

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the existing HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath);

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Create a grid div
            Aspose.Html.HTMLElement gridDiv = (Aspose.Html.HTMLElement)doc.CreateElement("div");
            gridDiv.SetAttribute("class", "grid");

            // Create a cell child div
            Aspose.Html.HTMLElement cellDiv = (Aspose.Html.HTMLElement)doc.CreateElement("div");
            cellDiv.SetAttribute("class", "cell");

            // Append the cell to the grid div
            gridDiv.AppendChild(cellDiv);

            // Append the grid div to the body
            body.AppendChild(gridDiv);

            // Save the modified document
            doc.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}