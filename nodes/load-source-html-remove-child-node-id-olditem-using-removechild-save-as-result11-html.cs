// Load source.html, remove child node with ID 'oldItem' using RemoveChild, and save as result11.html.

using System;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "result11.html";

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<html><body><div id='oldItem'>Remove me</div><p>Keep me</p></body></html>");
            }

            // Load document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the element with ID 'oldItem' and remove it
            Aspose.Html.HTMLElement oldItem = document.GetElementById("oldItem") as Aspose.Html.HTMLElement;
            if (oldItem != null && oldItem.ParentNode != null)
            {
                oldItem.ParentNode.RemoveChild(oldItem);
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