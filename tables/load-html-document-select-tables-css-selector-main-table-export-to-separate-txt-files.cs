// Load an HTML document, select tables using CSS selector "main table", and export each to separate TXT files.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal sample HTML file if it does not exist
            string htmlPath = "sample.html";
            string htmlContent = "<html><body><main><table><tr><td>Cell1</td></tr></table><table><tr><td>Cell2</td></tr></table></main></body></html>";
            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, htmlContent);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Select all tables inside the <main> element using CSS selector "main table"
            Aspose.Html.Collections.NodeList tables = document.QuerySelectorAll("main table");

            // Export each table to a separate TXT file
            for (int i = 0; i < tables.Length; i++)
            {
                Aspose.Html.Dom.Element table = (Aspose.Html.Dom.Element)tables[i];
                string text = table.TextContent;
                string txtPath = $"table{i + 1}.txt";
                System.IO.File.WriteAllText(txtPath, text);
            }

            Console.WriteLine("Tables exported successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}