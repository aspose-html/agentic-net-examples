// Extract text from ".product-specs li" elements using document.QuerySelectorAll('.product-specs li') and save to product_specs.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = @"<html><body><ul class='product-specs'><li>Spec 1</li><li>Spec 2</li></ul></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var elements = document.QuerySelectorAll(".product-specs li");
            var lines = new List<string>();
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                lines.Add(element.InnerHTML);
            }
            File.WriteAllLines("product_specs.txt", lines);
            Console.WriteLine("Extracted specifications saved to product_specs.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}