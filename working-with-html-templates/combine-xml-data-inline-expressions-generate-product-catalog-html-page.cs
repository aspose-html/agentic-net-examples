// Combine XML data with inline expressions to generate a product catalog HTML page.

using System;
using System.Text;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Sample XML data representing dealers and their cars
            string xmlContent = @"<Catalog>
    <Dealer>
        <Name>AutoWorld</Name>
        <Car>
            <Id>AW-1001</Id>
            <Model>2020</Model>
            <Price>22000</Price>
        </Car>
        <Car>
            <Id>AW-1002</Id>
            <Model>2021</Model>
            <Price>25000</Price>
        </Car>
    </Dealer>
    <Dealer>
        <Name>SpeedMotors</Name>
        <Car>
            <Id>SM-2001</Id>
            <Model>2019</Model>
            <Price>18000</Price>
        </Car>
    </Dealer>
</Catalog>";

            // Load XML into an HTMLDocument (using two‑argument constructor)
            Aspose.Html.HTMLDocument xmlDoc = new Aspose.Html.HTMLDocument(xmlContent, "about:blank");

            // Prepare HTML output using StringBuilder
            StringBuilder htmlBuilder = new StringBuilder();
            htmlBuilder.AppendLine("<!DOCTYPE html>");
            htmlBuilder.AppendLine("<html>");
            htmlBuilder.AppendLine("<head><meta charset=\"UTF-8\"><title>Product Catalog</title></head>");
            htmlBuilder.AppendLine("<body>");
            htmlBuilder.AppendLine("<h1>Product Catalog</h1>");
            htmlBuilder.AppendLine("<table border=\"1\" cellspacing=\"0\" cellpadding=\"5\">");
            htmlBuilder.AppendLine("<tr><th>Dealer</th><th>Car ID</th><th>Model</th><th>Price</th></tr>");

            // XPath to select all Dealer nodes
            Aspose.Html.Dom.XPath.IXPathResult dealers = xmlDoc.Evaluate("//Dealer", xmlDoc, xmlDoc.CreateNSResolver(xmlDoc), Aspose.Html.Dom.XPath.XPathResultType.Any, null);
            Aspose.Html.Dom.Node dealerNode;
            while ((dealerNode = dealers.IterateNext()) != null)
            {
                // Get dealer name
                Aspose.Html.Dom.XPath.IXPathResult dealerNameResult = xmlDoc.Evaluate("string(Name)", dealerNode, xmlDoc.CreateNSResolver(xmlDoc), Aspose.Html.Dom.XPath.XPathResultType.String, null);
                string dealerName = dealerNameResult.StringValue;

                // XPath to select all Car nodes under the current dealer
                Aspose.Html.Dom.XPath.IXPathResult cars = xmlDoc.Evaluate("Car", dealerNode, xmlDoc.CreateNSResolver(xmlDoc), Aspose.Html.Dom.XPath.XPathResultType.Any, null);
                Aspose.Html.Dom.Node carNode;
                while ((carNode = cars.IterateNext()) != null)
                {
                    // Car Id
                    Aspose.Html.Dom.XPath.IXPathResult idResult = xmlDoc.Evaluate("string(Id)", carNode, xmlDoc.CreateNSResolver(xmlDoc), Aspose.Html.Dom.XPath.XPathResultType.String, null);
                    string carId = idResult.StringValue;

                    // Model
                    Aspose.Html.Dom.XPath.IXPathResult modelResult = xmlDoc.Evaluate("string(Model)", carNode, xmlDoc.CreateNSResolver(xmlDoc), Aspose.Html.Dom.XPath.XPathResultType.String, null);
                    string model = modelResult.StringValue;

                    // Price
                    Aspose.Html.Dom.XPath.IXPathResult priceResult = xmlDoc.Evaluate("string(Price)", carNode, xmlDoc.CreateNSResolver(xmlDoc), Aspose.Html.Dom.XPath.XPathResultType.String, null);
                    string price = priceResult.StringValue;

                    // Append row to HTML table
                    htmlBuilder.AppendLine($"<tr><td>{System.Net.WebUtility.HtmlEncode(dealerName)}</td><td>{System.Net.WebUtility.HtmlEncode(carId)}</td><td>{System.Net.WebUtility.HtmlEncode(model)}</td><td>{System.Net.WebUtility.HtmlEncode(price)}</td></tr>");
                }
            }

            // Close HTML tags
            htmlBuilder.AppendLine("</table>");
            htmlBuilder.AppendLine("</body>");
            htmlBuilder.AppendLine("</html>");

            // Create output HTMLDocument from the generated HTML string
            Aspose.Html.HTMLDocument outputDoc = new Aspose.Html.HTMLDocument(htmlBuilder.ToString(), "about:blank");

            // Define output file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ProductCatalog.html");

            // Save the HTML document to file
            outputDoc.Save(outputPath);

            Console.WriteLine($"Product catalog generated successfully at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred while generating the product catalog:");
            Console.WriteLine(ex.Message);
        }
    }
}