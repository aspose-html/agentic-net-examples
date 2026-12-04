// Add a div with a background-color style attribute to an empty HTMLDocument and save as styledDiv.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create an empty HTML document with minimal structure
            var document = new Aspose.Html.HTMLDocument("<html><head></head><body></body></html>", "about:blank");

            // Get the <body> element
            Aspose.Html.Collections.HTMLCollection bodyCollection = document.GetElementsByTagName("body");
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodyCollection[0];

            // Create a <div> element
            Aspose.Html.Dom.Element divElementRaw = document.CreateElement("div");
            Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)divElementRaw;

            // Set background color style
            div.Style.BackgroundColor = "lightblue";

            // Append the <div> to the body
            body.AppendChild(div);

            // Save the document
            document.Save("styledDiv.html");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}