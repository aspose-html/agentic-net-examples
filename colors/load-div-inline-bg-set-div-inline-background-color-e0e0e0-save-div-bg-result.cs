// Load div_inline_bg.html, set <div> inline background-color to #e0e0e0, save div_bg_result.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load the HTML file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("div_inline_bg.html");

            // Find the first <div> element
            Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)document.QuerySelector("div");
            if (div != null)
            {
                // Set inline background color
                div.Style.BackgroundColor = "#e0e0e0";
            }

            // Save the modified document
            document.Save("div_bg_result.html");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}