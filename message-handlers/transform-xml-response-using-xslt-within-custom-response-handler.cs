// Transform XML response using XSLT within a custom response handler.

using System;

class XsltResponseHandler : Aspose.Html.Net.MessageHandler
{
    private readonly string _xsltPath;
    public XsltResponseHandler(string xsltPath)
    {
        _xsltPath = xsltPath;
    }
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
        if (context.Response.Content == null)
            return;
        string xmlText = context.Response.Content.ReadAsString();
        System.Xml.Xsl.XslCompiledTransform xslt = new System.Xml.Xsl.XslCompiledTransform();
        xslt.Load(_xsltPath);
        using (System.IO.StringReader sr = new System.IO.StringReader(xmlText))
        using (System.Xml.XmlReader xr = System.Xml.XmlReader.Create(sr))
        using (System.IO.StringWriter sw = new System.IO.StringWriter())
        {
            xslt.Transform(xr, null, sw);
            string transformed = sw.ToString();
            Console.WriteLine(transformed);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();

            string xsltPath = "transform.xslt";
            if (!System.IO.File.Exists(xsltPath))
            {
                string xsltContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<xsl:stylesheet version=""1.0"" xmlns:xsl=""http://www.w3.org/1999/XSL/Transform"">
  <xsl:output method=""xml"" indent=""yes""/>
  <xsl:template match=""/"">
    <result>
      <xsl:copy-of select=""*""/>
    </result>
  </xsl:template>
</xsl:stylesheet>";
                System.IO.File.WriteAllText(xsltPath, xsltContent);
            }

            network.MessageHandlers.Add(new XsltResponseHandler(xsltPath));

            string xmlUrl = "https://www.w3schools.com/xml/note.xml";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(xmlUrl, xmlUrl, configuration))
            {
                // The custom handler will output the transformed XML.
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}