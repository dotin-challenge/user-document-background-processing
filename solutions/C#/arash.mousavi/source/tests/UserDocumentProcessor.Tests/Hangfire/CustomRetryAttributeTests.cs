using FluentAssertions;
using global::Hangfire.States;
using UserDocumentProcessor.Infrastructure.Hangfire;

namespace UserDocumentProcessor.Tests.Hangfire;

public class CustomRetryAttributeTests
{
    [Fact]
    public void CustomRetryAttribute_ShouldBeCreatedWithoutError()
    {
        var attribute = new CustomRetryAttribute();
        attribute.Should().NotBeNull();
    }

    [Fact]
    public void CustomRetryAttribute_ShouldImplementIElectStateFilter()
    {
        var attribute = new CustomRetryAttribute();
        attribute.Should().BeAssignableTo<IElectStateFilter>();
    }

    [Fact]
    public void CustomRetryAttribute_ShouldImplementIApplyStateFilter()
    {
        var attribute = new CustomRetryAttribute();
        attribute.Should().BeAssignableTo<IApplyStateFilter>();
    }
}
