using System.Net;
using PrintingEpson.Models;

namespace PrintingEpson.Services;

public interface IHttpListenerService
{
    HttpListener HttpListener { get; }
    bool IsRunning { get; set; }
    string LastCommand { get; set; }
    
    Task StartHttpListenerAsync(string uriPrefix);
    Task StopHttpListenerAsync();
    Task ProcessHttpRequestAsync(HttpListenerContext context);
    event EventHandler<string>? CommandReceived;
    event EventHandler<PrintRequest>? PrintRequestReceived;
}
