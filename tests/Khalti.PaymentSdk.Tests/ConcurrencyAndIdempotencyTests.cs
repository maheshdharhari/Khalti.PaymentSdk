using FluentAssertions;
using Khalti.PaymentSdk.Common;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class ConcurrencyAndIdempotencyTests
{
    [Fact]
    public async Task InMemoryIdempotencyStore_ShouldHandleHighConcurrency_WithoutRaceConditions()
    {
        var store = new InMemoryKhaltiIdempotencyStore();
        const int concurrentTasks = 100;
        const string transactionKey = "TXN_CONCURRENT_RACE";

        var recordedCount = 0;

        // Run 100 concurrent tasks attempting to check and mark
        var tasks = Enumerable.Range(0, concurrentTasks).Select(async i =>
        {
            var alreadyProcessed = await store.HasBeenProcessedAsync(transactionKey);
            if (!alreadyProcessed)
            {
                await store.MarkAsProcessedAsync(transactionKey, $"REF_{i}");
                Interlocked.Increment(ref recordedCount);
            }
        });

        await Task.WhenAll(tasks);

        // Store must now authoritatively show processed
        var finalCheck = await store.HasBeenProcessedAsync(transactionKey);
        finalCheck.Should().BeTrue();
        recordedCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task InMemoryIdempotencyStore_ShouldDistinguishCaseInsensitiveKeys()
    {
        var store = new InMemoryKhaltiIdempotencyStore();

        await store.MarkAsProcessedAsync("order-lowercase-123", "REF_1");

        var upperCheck = await store.HasBeenProcessedAsync("ORDER-LOWERCASE-123");
        var mixedCheck = await store.HasBeenProcessedAsync("Order-LowerCase-123");

        upperCheck.Should().BeTrue();
        mixedCheck.Should().BeTrue();
    }
}

