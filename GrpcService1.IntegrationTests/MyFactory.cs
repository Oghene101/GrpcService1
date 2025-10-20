using Basics;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;

namespace GrpcService1.IntegrationTests;

public class MyFactory<TEntryPoint> : WebApplicationFactory<ApiEntryPoint>
    where TEntryPoint : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");
        builder.ConfigureTestServices(services => { });
        builder.UseTestServer();

        base.ConfigureWebHost(builder);
    }

    public FirstServiceDefinition.FirstServiceDefinitionClient CreateGrpcClient()
    {
        var httpClient =  CreateClient();
        var channel = GrpcChannel.ForAddress(httpClient.BaseAddress!, new GrpcChannelOptions
        {
            HttpClient = httpClient
        });

        return new FirstServiceDefinition.FirstServiceDefinitionClient(channel);
    }
}   