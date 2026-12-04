// Insert a copyright notice immediately after the first heading to assert ownership.

using System;

class Program
{
    static void Main()
    {
        // Example: Load HTML document and save to file
        // Copyright © 2026 Your Company. All rights reserved.
        try
        {
            string url = "https://example.com";
            string outputPath = "output.html";
            var document = new Aspose.Html.HTMLDocument(url);
            document.Title = "Sample Title";
            document.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}