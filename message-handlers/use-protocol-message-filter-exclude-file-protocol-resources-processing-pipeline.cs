// Use ProtocolMessageFilter to exclude file protocol resources from processing in the pipeline.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
                networkService.MessageHandlers.Add(new FileProtocolFilterHandler());

                Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage("https://example.com");
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request, configuration))
                {
                    System.Console.WriteLine("Document title: " + document.Title);
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    class FileProtocolFilterHandler : Aspose.Html.Net.MessageHandler
    {
        public FileProtocolFilterHandler()
        {
            this.Filters.Add(new Aspose.Html.Net.MessageFilters.ProtocolMessageFilter("file"));
        }

        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            this.Next(context);
        }
    }
}