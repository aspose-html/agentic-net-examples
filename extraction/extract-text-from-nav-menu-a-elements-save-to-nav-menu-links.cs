// Extract text from ".nav-menu a" elements using document.QuerySelectorAll('.nav-menu a') and save to nav_menu_links.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a navigation menu
            string htmlContent = @"
                <html>
                    <body>
                        <nav class='nav-menu'>
                            <a href='link1.html'>Home</a>
                            <a href='link2.html'>About</a>
                            <a href='link3.html'>Contact</a>
                        </nav>
                    </body>
                </html>";

            // Load the HTML content into an Aspose HTMLDocument
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Select all anchor elements inside elements with class 'nav-menu'
                Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".nav-menu a");

                // Write the extracted link texts to a file
                using (StreamWriter writer = new StreamWriter("nav_menu_links.txt"))
                {
                    foreach (Aspose.Html.HTMLElement element in elements)
                    {
                        string text = element.TextContent != null ? element.TextContent.Trim() : string.Empty;
                        writer.WriteLine(text);
                    }
                }
            }

            Console.WriteLine("Extraction completed. Output saved to nav_menu_links.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}