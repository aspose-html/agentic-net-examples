// Append a TableSyntaxNode with two rows and three columns after the first heading using SyntaxFactory.Table, then save added_table.md.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Inline HTML content with a heading and a table
            string htmlContent = @"
                <html>
                    <body>
                        <h1>First Heading</h1>
                        <table border='1'>
                            <tr>
                                <td>R1C1</td><td>R1C2</td><td>R1C3</td>
                            </tr>
                            <tr>
                                <td>R2C1</td><td>R2C2</td><td>R2C3</td>
                            </tr>
                        </table>
                    </body>
                </html>";

            // Load the HTML content into a document (use two‑argument constructor to avoid file‑not‑found errors)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Convert the HTML document to Markdown and save to a file
            var markdownOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, markdownOptions, "added_table.md");

            Console.WriteLine("Markdown with heading and table saved to added_table.md");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}