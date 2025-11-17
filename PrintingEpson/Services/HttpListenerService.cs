using System.Net;
using System.Text;
using System.Text.Json;
using PrintingEpson.Models;

namespace PrintingEpson.Services;

public class HttpListenerService : IHttpListenerService
{
    public HttpListener HttpListener { get; set; } = new HttpListener();
    public bool IsRunning { get; set; } = true;
    public string LastCommand { get; set; } = string.Empty;
    
    public event EventHandler<string>? CommandReceived;
    public event EventHandler<PrintRequest>? PrintRequestReceived;

    public async Task StartHttpListenerAsync(string uriPrefix)
    {
        HttpListener = new HttpListener();
        HttpListener.Prefixes.Add(uriPrefix);

        try
        {
            HttpListener.Start();
            Console.WriteLine($"HTTP Listener started on {uriPrefix}");
            Console.WriteLine("Waiting for HTTP requests...");

            while (IsRunning)
            {
                try
                {
                    var context = await HttpListener.GetContextAsync();
                    _ = Task.Run(() => ProcessHttpRequestAsync(context));
                }
                catch (ObjectDisposedException)
                {
                    // Listener was stopped, exit gracefully
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"HTTP Listener error: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to start HTTP Listener: {ex.Message}");
            Console.WriteLine("Make sure you have administrator privileges or try a different port.");
        }
    }

    public async Task StopHttpListenerAsync()
    {
        IsRunning = false;
        if (HttpListener.IsListening)
        {
            HttpListener.Stop();
            Console.WriteLine("HTTP Listener stopped.");
        }
        await Task.CompletedTask;
    }

    public async Task ProcessHttpRequestAsync(HttpListenerContext context)
    {
        try
        {
            var request = context.Request;
            var response = context.Response;

            // Set CORS headers for web requests
            response.Headers.Add("Access-Control-Allow-Origin", "*");
            response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
            response.Headers.Add("Access-Control-Allow-Headers", "Content-Type");

            if (request.HttpMethod == "OPTIONS")
            {
                response.StatusCode = 200;
                response.Close();
                return;
            }

            string command = string.Empty;
            string responseMessage = "OK";
            PrintRequest? printRequest = null;

            if (request.HttpMethod == "GET")
            {
                // Get command from query string
                command = request.QueryString["command"] ?? string.Empty;
            }
            else if (request.HttpMethod == "POST")
            {
                // Get command from request body
                using var reader = new StreamReader(request.InputStream, request.ContentEncoding);
                var requestBody = await reader.ReadToEndAsync();
                
                // Try to parse as JSON first
                try
                {
                    printRequest = JsonSerializer.Deserialize<PrintRequest>(requestBody);
                    if (printRequest != null && !string.IsNullOrEmpty(printRequest.Command))
                    {
                        command = printRequest.Command;
                    }
                }
                catch (JsonException)
                {
                    // If JSON parsing fails, treat as plain text command
                    command = requestBody;
                }
            }

            if (!string.IsNullOrEmpty(command))
            {
                LastCommand = command;
                Console.WriteLine($"Received command: {command}");
                
                // If we have a print request with receipt data, trigger the print request event
                if (printRequest != null && printRequest.Command.ToLower() == "print" && printRequest.Receipt != null)
                {
                    Console.WriteLine("Print request with receipt data received");
                    PrintRequestReceived?.Invoke(this, printRequest);
                    responseMessage = $"Print request with receipt data received successfully";
                }
                else
                {
                    // Trigger the regular command received event
                    CommandReceived?.Invoke(this, command);
                    responseMessage = $"Command '{command}' received successfully";
                }
            }
            else
            {
                responseMessage = "No command provided. Send command via GET ?command=yourcommand or POST body (JSON or plain text)";
            }

            // Send response
            var responseBytes = Encoding.UTF8.GetBytes(responseMessage);
            response.ContentType = "text/plain; charset=utf-8";
            response.ContentLength64 = responseBytes.Length;
            await response.OutputStream.WriteAsync(responseBytes, 0, responseBytes.Length);
            response.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing HTTP request: {ex.Message}");
            try
            {
                context.Response.StatusCode = 500;
                context.Response.Close();
            }
            catch
            {
                // Response might already be closed
            }
        }
    }
}
