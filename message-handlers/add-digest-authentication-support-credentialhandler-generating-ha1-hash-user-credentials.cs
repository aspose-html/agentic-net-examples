// Add Digest authentication support in CredentialHandler by generating HA1 hash from user credentials.

using System;
using System.Text;
using System.Security.Cryptography;
using Aspose.Html.Net;
using Aspose.Html.Services;
using Aspose.Html;

class DigestAuthHandler : Aspose.Html.Net.MessageHandler
{
    private string _realm = "example";

    private static string ComputeHA1(string username, string password, string realm)
    {
        using (MD5 md5 = MD5.Create())
        {
            byte[] input = Encoding.UTF8.GetBytes($"{username}:{realm}:{password}");
            byte[] hash = md5.ComputeHash(input);
            StringBuilder sb = new StringBuilder();
            foreach (byte b in hash)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        // Add Digest Authorization header before sending request
        var request = context.Request;
        if (request.Headers["Authorization"] == null && request.Credentials is System.Net.NetworkCredential cred)
        {
            string ha1 = ComputeHA1(cred.UserName, cred.Password, _realm);
            request.Headers["Authorization"] = $"Digest username=\"{cred.UserName}\", realm=\"{_realm}\", response=\"{ha1}\"";
        }

        // Proceed with the request/response pipeline
        Next(context);

        // If server responded with 401, extract realm for future requests
        if (context.Response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            string wwwAuth = context.Response.Headers["WWW-Authenticate"];
            if (!string.IsNullOrEmpty(wwwAuth))
            {
                foreach (string part in wwwAuth.Split(','))
                {
                    string trimmed = part.Trim();
                    if (trimmed.StartsWith("realm=", StringComparison.OrdinalIgnoreCase))
                    {
                        string value = trimmed.Substring(6).Trim('\"');
                        _realm = value;
                        break;
                    }
                }
            }
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Configure Aspose.HTML and add the custom Digest authentication handler
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new DigestAuthHandler());

            // Create a request that requires Digest authentication
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage("https://httpbin.org/digest-auth/auth/user/passwd");
            request.Credentials = new System.Net.NetworkCredential("user", "passwd");
            request.PreAuthenticate = true;

            // Load the document using the request and configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request, configuration))
            {
                System.Console.WriteLine("Document title: " + document.Title);
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}