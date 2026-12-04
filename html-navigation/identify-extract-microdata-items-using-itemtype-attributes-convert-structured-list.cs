// Identify and extract microdata items using itemtype attributes and convert them to a structured list.

using System;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with microdata
            string htmlContent = @"
                <html>
                <body>
                    <div itemscope itemtype=""http://schema.org/Person"">
                        <span itemprop=""name"">John Doe</span>
                        <span itemprop=""jobTitle"">Software Engineer</span>
                        <div itemprop=""address"" itemscope itemtype=""http://schema.org/PostalAddress"">
                            <span itemprop=""streetAddress"">123 Main St</span>
                            <span itemprop=""addressLocality"">Anytown</span>
                        </div>
                    </div>
                    <div itemscope itemtype=""http://schema.org/Article"">
                        <h1 itemprop=""headline"">Sample Article</h1>
                        <p itemprop=""author"">Jane Smith</p>
                    </div>
                </body>
                </html>";

            // Load HTML document from string
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Find all elements with itemscope (microdata items)
                var itemsNodeList = document.QuerySelectorAll("[itemscope]");
                var extractedItems = new List<Dictionary<string, string>>();

                for (int i = 0; i < itemsNodeList.Length; i++)
                {
                    var itemElement = itemsNodeList[i] as HTMLElement;
                    if (itemElement == null)
                        continue;

                    var itemType = itemElement.GetAttribute("itemtype") ?? string.Empty;
                    var itemDict = new Dictionary<string, string>
                    {
                        { "type", itemType }
                    };

                    // Find all descendant elements with itemprop within this item
                    var propsNodeList = itemElement.QuerySelectorAll("[itemprop]");
                    for (int j = 0; j < propsNodeList.Length; j++)
                    {
                        var propElement = propsNodeList[j] as HTMLElement;
                        if (propElement == null)
                            continue;

                        var propName = propElement.GetAttribute("itemprop") ?? string.Empty;
                        var propValue = propElement.TextContent?.Trim() ?? string.Empty;

                        // If the property itself is a nested itemscope, skip its inner text to avoid duplication
                        if (propElement.HasAttribute("itemscope"))
                            continue;

                        if (!string.IsNullOrEmpty(propName))
                        {
                            // If the same property appears multiple times, concatenate values
                            if (itemDict.ContainsKey(propName))
                                itemDict[propName] = itemDict[propName] + "; " + propValue;
                            else
                                itemDict[propName] = propValue;
                        }
                    }

                    extractedItems.Add(itemDict);
                }

                // Serialize result to JSON and output
                string json = JsonSerializer.Serialize(extractedItems, new JsonSerializerOptions { WriteIndented = true });
                System.Console.WriteLine(json);
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}