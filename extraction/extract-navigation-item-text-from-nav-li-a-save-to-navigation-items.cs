// Extract navigation item text from "nav li a" using document.QuerySelectorAll('nav li a') and save to navigation_items.txt.

using System;
using System.Text;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with navigation links
            string htmlContent = @"
                <html>
                    <body>
                        <nav>
                            <ul>
                                <li><a href='page1.html'>Home</a></li>
                                <li><a href='page2.html'>About</a></li>
                                <li><a href='page3.html'>Contact</a></li>
                            </ul>
                        </nav>
                    </body>
                </html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all navigation anchor elements
            var nodeList = document.QuerySelectorAll("nav li a");

            var sb = new StringBuilder();

            // Iterate over the Aspose.Html.Collections.NodeList and extract text
            for (int i = 0; i < nodeList.Length; i++)
            {
                var element = nodeList[i] as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    sb.AppendLine(element.TextContent);
                }
            }

            // Save extracted navigation items to a text file
            File.WriteAllText("navigation_items.txt", sb.ToString());

            Console.WriteLine("Navigation items extracted and saved to navigation_items.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}