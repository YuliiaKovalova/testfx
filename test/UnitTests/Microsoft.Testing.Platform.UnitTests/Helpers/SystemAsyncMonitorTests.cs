// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using Microsoft.Testing.Platform.Helpers;

namespace Microsoft.Testing.Platform.UnitTests;

[TestClass]
public sealed class SystemAsyncMonitorTests
{
    private static readonly TimeSpan CompletionLimit = TimeSpan.FromSeconds(30);

    public TestContext TestContext { get; set; }

    [TestMethod]
    public async Task AsyncMonitor_ShouldCorrectlyLock()
    {
        using var monitor = (SystemAsyncMonitor)new SystemMonitorAsyncFactory().Create();
        IDisposable first = await monitor.LockAsync(CompletionLimit);

        Task<IDisposable> second = monitor.LockAsync(CompletionLimit);
        Task<IDisposable> third = monitor.LockAsync(TestContext.CancellationToken);
        Assert.IsFalse(second.IsCompleted);
        Assert.IsFalse(third.IsCompleted);

        first.Dispose();

        // SemaphoreSlim does not guarantee which pending waiter is released first.
        Task any = Task.WhenAny(second, third);
        await any.TimeoutAfterAsync(CompletionLimit);
        Task<IDisposable> winner = second.IsCompleted ? second : third;
        Task<IDisposable> loser = winner == second ? third : second;
        Assert.IsFalse(loser.IsCompleted, "Only one waiter can own the lock.");

        (await winner).Dispose();
        await loser.TimeoutAfterAsync(CompletionLimit);
        (await loser).Dispose();
    }

    [TestMethod]
    public async Task LockAsync_WhenTimeoutExpires_ThrowsWithoutReleasingTheOwnersLock()
    {
        using var monitor = (SystemAsyncMonitor)new SystemMonitorAsyncFactory().Create();
        using IDisposable owner = await monitor.LockAsync(CompletionLimit);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => monitor.LockAsync(TimeSpan.Zero));

        Task<IDisposable> next = monitor.LockAsync(TestContext.CancellationToken);
        Assert.IsFalse(next.IsCompleted);
    }
}
