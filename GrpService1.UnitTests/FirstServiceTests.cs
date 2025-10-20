using Basics;
using FluentAssertions;
using GrpcService1.Services;
using GrpService1.UnitTests.Helpers;

namespace GrpService1.UnitTests;

public class FirstServiceTests
{
    private static IFirstService Sut => new FirstService();

    [Fact]
    public async Task Unary_Should_Return_An_Object()
    {
        //Arrange
        var request = new Request
        {
            Content = "Message"
        };

        var callContext = new TestServerCallContext();
        var expectedResponse = new Response()
        {
            Message = "Message from server"
        };
        //Act
        var actualResponse = await Sut.Unary(request, callContext);
        //Assert
        actualResponse.Should().BeEquivalentTo(expectedResponse);
    }
}