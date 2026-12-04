// Load source.html, create a new 'span' element with class 'label', append to element with ID 'info', and save as result8.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load the source HTML file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("source.html");

            // Create a new <span class="label"> element
            Aspose.Html.HTMLElement span = (Aspose.Html.HTMLElement)document.CreateElement("span");
            span.SetAttribute("class", "label");

            // Find the element with id="info" and append the new span
            Aspose.Html.HTMLElement infoElement = (Aspose.Html.HTMLElement)document.QuerySelector("#info");
            if (infoElement != null)
            {
                infoElement.AppendChild(span);
            }

            // Save the modified document
            document.Save("result8.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}