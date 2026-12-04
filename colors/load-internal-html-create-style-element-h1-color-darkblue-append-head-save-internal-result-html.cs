// Load internal.html, create style element with h1 { color: DarkBlue; }, append to head, save internal_result.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Load the HTML document from a file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("internal.html");

            // Retrieve the <head> element
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length == 0)
            {
                throw new Exception("The <head> element was not found in the document.");
            }
            Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)headCollection[0];

            // Create a <style> element with the desired CSS
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "h1 { color: DarkBlue; }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document
            document.Save("internal_result.html");

            Console.WriteLine("Document saved successfully to internal_result.html.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}