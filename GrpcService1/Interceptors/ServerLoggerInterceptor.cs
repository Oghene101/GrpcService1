using Grpc.Core;
using Grpc.Core.Interceptors;

namespace GrpcService1.Interceptors;

public class ServerLoggerInterceptor(
    ILogger<ServerLoggerInterceptor> logger) : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(TRequest request, ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        logger.LogInformation("Server intercepting here !!!");
        return await continuation(request, context);
    }
}