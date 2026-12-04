// Extract promo paragraph text from ".promo p" using document.QuerySelectorAll('.promo p') and save to promo_paragraphs.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with .promo paragraphs
            string htmlContent = @"
                <html>
                    <body>
                        <div class='promo'>
                            <p>First promotional paragraph.</p>
                            <p>Second promotional paragraph.</p>
                        </div>
                        <div class='promo'>
                            <p>Third promotional paragraph.</p>
                        </div>
                    </body>
                </html>";

            // Load HTML document from string
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Select all paragraphs inside elements with class 'promo'
            Aspose.Html.Collections.NodeList promoNodes = document.QuerySelectorAll(".promo p");

            // Extract text from each selected node
            string[] paragraphs = new string[promoNodes.Length];
            for (int i = 0; i < promoNodes.Length; i++)
            {
                Node node = promoNodes[i];
                paragraphs[i] = node.TextContent ?? string.Empty;
            }

            // Combine paragraphs with line breaks
            string outputText = string.Join(Environment.NewLine, paragraphs);

            // Save to file
            string outputPath = "promo_paragraphs.txt";
            File.WriteAllText(outputPath, outputText);

            Console.WriteLine($"Extracted {promoNodes.Length} paragraph(s) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}