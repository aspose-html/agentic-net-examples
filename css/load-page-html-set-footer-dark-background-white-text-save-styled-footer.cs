// Load page.html, set style attribute on footer to dark background and white text, and save styled_footer.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load the HTML file
            var document = new Aspose.Html.HTMLDocument("page.html");

            // Find the first <footer> element
            var footers = document.GetElementsByTagName("footer");
            if (footers.Length > 0)
            {
                var footer = (Aspose.Html.HTMLElement)footers[0];
                // Apply dark background and white text via inline style
                footer.SetAttribute("style", "background-color:#333333;color:#FFFFFF;");
            }

            // Save the modified document
            document.Save("styled_footer.html");
            Console.WriteLine("Styled HTML saved to styled_footer.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}