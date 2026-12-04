// Block external HTTP resources by adding a NetworkDisabledMessageHandler that permits file, about, and base64 protocols.

public sealed class NetworkDisabledMessageHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        string requestUri = context.Request.RequestUri == null ? string.Empty : context.Request.RequestUri.ToString();
        if (!string.IsNullOrEmpty(requestUri) &&
            !(requestUri.StartsWith("file:", System.StringComparison.OrdinalIgnoreCase) ||
              requestUri.StartsWith("about:", System.StringComparison.OrdinalIgnoreCase) ||
              requestUri.StartsWith("data:", System.StringComparison.OrdinalIgnoreCase)))
        {
            throw new System.InvalidOperationException("Only file, about, and data (base64) protocols are allowed.");
        }
        Next(context);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string htmlPath = "sample.html";
            string pdfPath = "output.pdf";

            System.IO.File.WriteAllText(htmlPath, "<html><body><h1>Hello World</h1></body></html>");

            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Insert(0, new NetworkDisabledMessageHandler());

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfPath))
            {
                document.RenderTo(device);
            }

            System.Console.WriteLine("PDF generated at: " + pdfPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}