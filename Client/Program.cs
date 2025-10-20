// See https://aka.ms/new-console-template for more information

using System.Security.Cryptography;
using Basics;
using Grpc.Core;
using Grpc.Health.V1;
using Grpc.Net.Client;
using Grpc.Net.Client.Configuration;

Console.WriteLine("Hello, World!");

var retryPolicy = new MethodConfig
{
    Names = { MethodName.Default },
    RetryPolicy = new RetryPolicy
    {
        MaxAttempts = 5,
        BackoffMultiplier = 1,
        InitialBackoff = TimeSpan.FromSeconds(1),
        MaxBackoff = TimeSpan.FromSeconds(0.5),
        RetryableStatusCodes = { StatusCode.Internal }
    }
};

var hedging = new MethodConfig
{
    Names = { MethodName.Default },
    HedgingPolicy = new HedgingPolicy
    {
        MaxAttempts = 5,
        NonFatalStatusCodes = { StatusCode.Internal },
        HedgingDelay = TimeSpan.FromSeconds(0.5),
    }
};

var options = new GrpcChannelOptions
{
    ServiceConfig = new ServiceConfig
    {
        MethodConfigs = { hedging }
    }
};

using var channel = GrpcChannel.ForAddress("https://localhost:7011", options);

//health checks
var healthClient = new Health.HealthClient(channel);
var healthResult = await healthClient.CheckAsync(new HealthCheckRequest());
Console.WriteLine($"Health status : {healthResult.Status} ");

var client = new FirstServiceDefinition.FirstServiceDefinitionClient(channel);
Unary();
//await ClientStreaming();
//await ServerStreaming();
//await BidirectionalStreaming();

Console.ReadLine();

// 1 request, 1 response
void Unary()
{
    var headers = new Metadata
    {
        { "grpc-accept-encoding", "gzip" }
    };

    var request = new Request { Content = "Hello you!" };
    var response = client.Unary(request, headers);
    //var response = client.Unary(request, deadline: DateTime.UtcNow.AddMilliseconds(3));
}

// stream request, 1 response
async Task ClientStreaming()
{
    var request = new Request { Content = "" };
    using var call = client.ClientStream();

    for (int i = 0; i < 1000; i++)
    {
        request.Content = $"{i.ToString()}, ";
        await call.RequestStream.WriteAsync(request);
    }

    await call.RequestStream.CompleteAsync();
    var response = await call;
    Console.WriteLine($"Response: {response.Message}");
}

// 1 request, streaming response
async Task ServerStreaming()
{
    var headers = new Metadata
    {
        new Metadata.Entry("my-first-key", "my-first-value"),
        new Metadata.Entry("my-second-key", "my-second-value")
    };

    try
    {
        using var call = client.ServerStream(new Request { Content = "Hello!" }, headers);
        await foreach (var response in call.ResponseStream.ReadAllAsync())
        {
            Console.Write(response.Message + ", ");
        }

        var myTrailers = call.GetTrailers();
        var myTrailerValue = call.GetTrailers().GetValue("a-trailer");
    }
    catch (RpcException ex) when (ex.StatusCode is StatusCode.DeadlineExceeded)
    {
        Console.WriteLine(ex);
        throw;
    }
}

async Task BidirectionalStreaming()
{
    using var call = client.BidirectionalStream();
    var request = new Request();
    for (int i = 0; i < 10; i++)
    {
        request.Content = $"{i.ToString()}, ";
        Console.WriteLine("Request: " + request.Content);
        await call.RequestStream.WriteAsync(request);
    }

    while (await call.ResponseStream.MoveNext())
    {
        var message = call.ResponseStream.Current;
        Console.WriteLine("Response: " + message);
    }

    await call.RequestStream.CompleteAsync();
}