using FluentAssertions;
using Khalti.PaymentSdk.Common;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class KhaltiIdempotencyStoreTests
{
    [Fact]
    public async Task InMemoryKhaltiIdempotencyStore_ShouldTrackProcessedState()
    {
        var store = new InMemoryKhaltiIdempotencyStore();

        var initial = await store.HasBeenProcessedAsync("TXN_100");
        initial.Should().BeFalse();

        await store.MarkAsProcessedAsync("TXN_100", "REF_GATEWAY_100");

        var after = await store.HasBeenProcessedAsync("TXN_100");
        after.Should().BeTrue();
    }

    [Fact]
    public async Task InMemoryKhaltiIdempotencyStore_ShouldHandleNullOrWhitespaceSafely()
    {
        var store = new InMemoryKhaltiIdempotencyStore();

        var res = await store.HasBeenProcessedAsync("");
        res.Should().BeFalse();

        var act = () => store.MarkAsProcessedAsync("", "REF");
        await act.Should().ThrowAsync<ArgumentException>();
    }
}

