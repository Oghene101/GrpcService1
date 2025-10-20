using Basics;
using FluentAssertions;

namespace GrpcService1.IntegrationTests;

public class FirstServiceTests(
    MyFactory<ApiEntryPoint> factory) : IClassFixture<MyFactory<ApiEntryPoint>>
{
    [Fact]
    public void GetUnaryMessage()
    {
        //Arrange
        var client = factory.CreateGrpcClient();
        var expectedResponse = new Response { Message = "Message from server" };

        //Act
        var actualResponse = client.Unary(new Request { Content = "Message" });
        
        //Assert
        actualResponse.Should().Be(expectedResponse);
    }
}