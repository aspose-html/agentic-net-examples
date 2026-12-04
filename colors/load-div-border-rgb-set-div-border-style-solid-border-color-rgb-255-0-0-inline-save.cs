// Load div_border_rgb.html, set <div> border-style solid and border-color rgb(255,0,0) inline, save div_border_rgb.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load the HTML file
            var document = new Aspose.Html.HTMLDocument("div_border_rgb.html");

            // Get the first <div> element
            var divCollection = document.GetElementsByTagName("div");
            if (divCollection.Length > 0)
            {
                var div = (Aspose.Html.HTMLElement)divCollection[0];
                // Set inline border style and color
                div.Style.BorderStyle = "solid";
                div.Style.BorderColor = "rgb(255,0,0)";
            }

            // Save the modified document back to the same file
            document.Save("div_border_rgb.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}