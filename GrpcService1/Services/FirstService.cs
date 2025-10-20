//using Basics;

using Basics;
using Grpc.Core;
using Microsoft.AspNetCore.Authorization;

namespace GrpcService1.Services;

public class FirstService : FirstServiceDefinition.FirstServiceDefinitionBase, IFirstService
{
    public override Task<Response> Unary(Request request, ServerCallContext context)
    {
        // if (context.RequestHeaders.All(x => x.Key != "grpc-previous-rpc-attempts"))
        // {
        //     throw new RpcException(new Status(StatusCode.Internal, "Not here: try again"));
        // }    

        var response = new Response { Message = request.Content + " from server" };
        return Task.FromResult(response);
    }

    public override async Task<Response> ClientStream(IAsyncStreamReader<Request> requestStream,
        ServerCallContext context)
    {
        var response = new Response { Message = "I got " };
        while (await requestStream.MoveNext())
        {
            response.Message += requestStream.Current.Content;
        }

        return response;
    }

    public override async Task ServerStream(Request request, IServerStreamWriter<Response> responseStream,
        ServerCallContext context)
    {
        var header1 = context.RequestHeaders.GetValue("my-first-key");

        var trailer = new Metadata.Entry("a-trailer", "a-trailer-value");
        context.ResponseTrailers.Add(trailer);

        for (int i = 0; i < 100; i++)
        {
            await responseStream.WriteAsync(new Response { Message = i.ToString() });
        }
    }

    public override async Task BidirectionalStream(IAsyncStreamReader<Request> requestStream,
        IServerStreamWriter<Response> responseStream,
        ServerCallContext context)
    {
        var response = new Response { Message = "I got" };
        while (await requestStream.MoveNext())
        {
            response.Message += requestStream.Current.Content;
            await responseStream.WriteAsync(response);
        }
    }
}