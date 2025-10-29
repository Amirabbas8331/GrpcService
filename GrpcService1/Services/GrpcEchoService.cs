using Grpc.Core;
namespace GrpcService1.Services;

public class GrpcEchoService :EchoService.EchoServiceBase
{
    public override Task<EchoResponse> SayHello(EchoRequest request, ServerCallContext context)
    {
        return Task.FromResult(new EchoResponse()
        {
            Message = $"Hi From {request.Name}"
        });
    }
    public override Task<EchoResponse> SayGoodbye(EchoRequest request, ServerCallContext context)
    {
        return Task.FromResult(new EchoResponse()
        {
            Message = $"GoodBye To {request.Name}"
        });
    }
}