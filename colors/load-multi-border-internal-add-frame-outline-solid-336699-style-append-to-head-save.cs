// Load multi_border_internal.html, create style element with .frame, .outline { border-style: solid; border-color: #336699; }, append to head, save multi_border_internal.html.

using System;
using System.Linq;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Load the existing HTML file
            HTMLDocument document = new HTMLDocument("multi_border_internal.html");

            // Get the <head> element
            HTMLElement head = (HTMLElement)Enumerable.First(document.GetElementsByTagName("head"));

            // Create a new <style> element with the desired CSS
            Element style = document.CreateElement("style");
            style.TextContent = ".frame, .outline { border-style: solid; border-color: #336699; }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document back to the same file
            document.Save("multi_border_internal.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}