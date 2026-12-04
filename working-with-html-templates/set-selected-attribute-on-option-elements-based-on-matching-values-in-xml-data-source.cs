// Set the selected attribute on option elements based on matching values in the XML data source.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // XML data source
            string xmlContent = "<Root><SelectedValue>2</SelectedValue></Root>";
            Aspose.Html.HTMLDocument xmlDoc = new Aspose.Html.HTMLDocument(xmlContent, "about:blank");
            Aspose.Html.Dom.XPath.IXPathResult selectedNode = xmlDoc.Evaluate("//SelectedValue", xmlDoc, null, Aspose.Html.Dom.XPath.XPathResultType.String, null);
            string selectedValue = selectedNode.StringValue;

            // HTML template
            string htmlContent = "<html><body><select id='mySelect'><option value='1'>One</option><option value='2'>Two</option><option value='3'>Three</option></select></body></html>";
            Aspose.Html.HTMLDocument htmlDoc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Set selected attribute on matching option elements
            Aspose.Html.Collections.HTMLCollection options = htmlDoc.GetElementsByTagName("option");
            for (int i = 0; i < options.Length; i++)
            {
                Aspose.Html.Dom.Element option = (Aspose.Html.Dom.Element)options[i];
                string value = option.GetAttribute("value");
                if (value == selectedValue)
                {
                    option.SetAttribute("selected", "selected");
                }
                else
                {
                    option.RemoveAttribute("selected");
                }
            }

            // Save the modified HTML
            string outputPath = "output.html";
            htmlDoc.Save(outputPath);
            System.Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}