// Load a local HTML document, remove a div element by ID using GetElementById and RemoveChild, and write the remaining div count to a report.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input and output paths
            string inputPath = "input.html";
            string reportPath = "report.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<div id='keep1'>First</div>
<div id='removeMe'>To be removed</div>
<div id='keep2'>Second</div>
<div>Third without id</div>
</body>
</html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Remove the div with the specified ID
            Aspose.Html.Dom.Element elementToRemove = document.GetElementById("removeMe");
            if (elementToRemove != null && elementToRemove.ParentNode != null)
            {
                elementToRemove.ParentNode.RemoveChild(elementToRemove);
            }

            // Count remaining div elements
            Aspose.Html.Collections.HTMLCollection divs = document.GetElementsByTagName("div");
            int remainingDivCount = divs.Length;

            // Write the count to a report file
            string reportContent = $"Remaining div count: {remainingDivCount}";
            System.IO.File.WriteAllText(reportPath, reportContent);

            // Optionally, save the modified HTML (not required by the task)
            // document.Save("modified.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}