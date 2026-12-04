// Load internal_hsla.html, add style rule for .footer { background-color: hsla(210,50%,60%,0.4); }, append to head, save internal_hsla.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load the existing HTML file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("internal_hsla.html");

            // Create a <style> element with the desired CSS rule
            Aspose.Html.HTMLStyleElement styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");
            string css = ".footer { background-color: hsla(210,50%,60%,0.4); }";
            Aspose.Html.Dom.Text textNode = document.CreateTextNode(css);
            styleElement.AppendChild(textNode);

            // Locate the <head> element; create it if missing
            Aspose.Html.HTMLElement head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            // Append the style element to the head
            head.AppendChild(styleElement);

            // Save the modified document back to the same file
            document.Save("internal_hsla.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}