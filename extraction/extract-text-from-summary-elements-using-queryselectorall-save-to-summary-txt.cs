// Extract text from elements matching CSS selector ".summary" using document.QuerySelectorAll('.summary') and save to summary.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with .summary elements
            string htmlContent = @"
                <html>
                    <body>
                        <div class='summary'>First summary text.</div>
                        <p class='summary'>Second summary text.</p>
                        <span class='summary'>Third summary text.</span>
                    </body>
                </html>";

            // Load HTML document from the string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all elements with class 'summary'
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".summary");

            // Collect inner HTML of each matched element
            var sb = new System.Text.StringBuilder();
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                sb.AppendLine(element.InnerHTML);
            }

            // Save the extracted text to a file
            System.IO.File.WriteAllText("summary.txt", sb.ToString());

            System.Console.WriteLine("Extraction completed. Output saved to summary.txt");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}