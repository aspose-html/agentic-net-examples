// Extract email addresses from mailto links and compile them into a plain‑text list.

using System;
using System.Collections.Generic;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with mailto links
            string htmlContent = @"
                <html>
                    <body>
                        <a href=""mailto:alice@example.com"">Email Alice</a>
                        <a href=""mailto:bob@example.org?subject=Hello"">Email Bob</a>
                        <a href=""https://example.com"">Regular Link</a>
                        <a href=""mailto:carol@example.net"">Email Carol</a>
                    </body>
                </html>";

            // Load HTML from string (use two‑argument constructor with a dummy base URI)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Find all anchor elements
                Aspose.Html.Collections.NodeList anchorNodes = document.QuerySelectorAll("a");
                List<string> emailList = new List<string>();

                foreach (Node node in anchorNodes)
                {
                    if (node is Element element)
                    {
                        string href = element.GetAttribute("href");
                        if (string.IsNullOrEmpty(href))
                            continue;

                        if (href.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
                        {
                            // Remove "mailto:" prefix and any query parameters
                            string emailPart = href.Substring("mailto:".Length);
                            int queryIndex = emailPart.IndexOf('?');
                            if (queryIndex >= 0)
                                emailPart = emailPart.Substring(0, queryIndex);

                            if (!string.IsNullOrWhiteSpace(emailPart) && !emailList.Contains(emailPart))
                                emailList.Add(emailPart);
                        }
                    }
                }

                // Output the extracted email addresses
                Console.WriteLine("Extracted email addresses:");
                foreach (string email in emailList)
                {
                    Console.WriteLine(email);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}