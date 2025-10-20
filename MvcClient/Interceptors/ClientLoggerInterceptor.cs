using Grpc.Core.Interceptors;

namespace MvcClient.Interceptors;

public class ClientLoggerInterceptor(
    ILogger<ClientLoggerInterceptor> logger) : Interceptor
{
    public override TResponse BlockingUnaryCall<TRequest, TResponse>(TRequest request,
        ClientInterceptorContext<TRequest, TResponse> context,
        BlockingUnaryCallContinuation<TRequest, TResponse> continuation)
    {
        logger.LogInformation("Starting the client call of type: {MethodName}, {MethodType} ",
            context.Method.FullName, context.Method.Type);

        return continuation(request, context);
    }
}