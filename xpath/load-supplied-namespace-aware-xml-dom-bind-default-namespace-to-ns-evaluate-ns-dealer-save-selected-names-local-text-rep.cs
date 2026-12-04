// Load the supplied namespace-aware XML DOM, bind its default namespace to prefix ns, evaluate //ns:Dealer, and save the selected names in a local text report.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.xml";
            if (!File.Exists(inputPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<Root xmlns=""http://example.com"">
    <Dealer>Dealer A</Dealer>
    <Dealer>Dealer B</Dealer>
</Root>";
                File.WriteAllText(inputPath, sampleXml);
            }

            HTMLDocument doc = new HTMLDocument(inputPath);

            IXPathResult dealers = doc.Evaluate("//ns:Dealer", doc, doc.CreateNSResolver(doc), XPathResultType.Any, null);

            StringBuilder reportBuilder = new StringBuilder();
            Node dealer;
            while ((dealer = dealers.IterateNext()) != null)
            {
                string name = dealer.TextContent.Trim();
                reportBuilder.AppendLine(name);
            }

            string reportPath = "report.txt";
            File.WriteAllText(reportPath, reportBuilder.ToString());

            Console.WriteLine("Report saved to " + reportPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}