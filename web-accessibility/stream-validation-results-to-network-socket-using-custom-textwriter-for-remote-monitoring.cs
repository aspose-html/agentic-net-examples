// Stream validation results to a network socket using a custom TextWriter for remote monitoring.

using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure a sample HTML file exists
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>");
            }

            // Connect to remote monitoring endpoint
            using (TcpClient client = new TcpClient("localhost", 9000))
            using (NetworkStream networkStream = client.GetStream())
            using (NetworkTextWriter remoteWriter = new NetworkTextWriter(networkStream))
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                Aspose.Html.Accessibility.AccessibilityValidator validator = new Aspose.Html.Accessibility.WebAccessibility().CreateValidator();
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);
                validationResult.SaveTo(remoteWriter, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
            }

            Console.WriteLine("Accessibility validation results streamed to remote monitor.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Custom TextWriter that writes to a NetworkStream
class NetworkTextWriter : TextWriter
{
    private readonly NetworkStream _stream;
    private readonly StreamWriter _innerWriter;

    public NetworkTextWriter(NetworkStream stream)
    {
        _stream = stream;
        _innerWriter = new StreamWriter(_stream) { AutoFlush = true };
    }

    public override Encoding Encoding => Encoding.UTF8;

    public override void Write(char value)
    {
        _innerWriter.Write(value);
    }

    public override void Write(string value)
    {
        _innerWriter.Write(value);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _innerWriter?.Dispose();
            _stream?.Dispose();
        }
        base.Dispose(disposing);
    }
}