// Load an HTML page, clone its head element, and prepend it to another document's head.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML contents
            string sourceHtml = "<!DOCTYPE html><html><head><title>Source</title><style>body {color:red;}</style></head><body><p>Source document</p></body></html>";
            string targetHtml = "<!DOCTYPE html><html><head><title>Target</title></head><body><p>Target document</p></body></html>";

            // Load source and target documents from inline HTML
            var sourceDoc = new Aspose.Html.HTMLDocument(sourceHtml, "about:blank");
            var targetDoc = new Aspose.Html.HTMLDocument(targetHtml, "about:blank");

            // Get the <head> element from the source document
            var sourceHead = sourceDoc.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (sourceHead == null)
                throw new InvalidOperationException("Source document does not contain a <head> element.");

            // Clone the source <head> (deep clone)
            var clonedHead = sourceHead.CloneNode(true) as Aspose.Html.HTMLElement;
            if (clonedHead == null)
                throw new InvalidOperationException("Failed to clone the <head> element.");

            // Get (or create) the <head> element in the target document
            var targetHead = targetDoc.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (targetHead == null)
            {
                targetHead = targetDoc.CreateElement("head") as Aspose.Html.HTMLElement;
                targetDoc.DocumentElement.InsertBefore(targetHead, targetDoc.Body);
            }

            // Prepend the cloned head to the target head
            if (targetHead.FirstChild != null)
                targetHead.InsertBefore(clonedHead, targetHead.FirstChild);
            else
                targetHead.AppendChild(clonedHead);

            // Save the modified target document
            string outputPath = "output.html";
            targetDoc.Save(outputPath);
            System.Console.WriteLine($"Modified document saved to '{outputPath}'.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}