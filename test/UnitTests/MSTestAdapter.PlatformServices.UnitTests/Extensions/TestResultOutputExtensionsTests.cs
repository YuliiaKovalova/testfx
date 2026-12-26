// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using AwesomeAssertions;

using Microsoft.VisualStudio.TestPlatform.MSTest.TestAdapter.Extensions;
using Microsoft.VisualStudio.TestPlatform.MSTestAdapter.PlatformServices;
using Microsoft.VisualStudio.TestPlatform.MSTestAdapter.PlatformServices.Interface.ObjectModel;

using Moq;

using TestFramework.ForTestingMSTest;

using ITestMethod = Microsoft.VisualStudio.TestPlatform.MSTestAdapter.PlatformServices.Interface.ObjectModel.ITestMethod;

namespace Microsoft.VisualStudio.TestPlatform.MSTestAdapter.UnitTests.Extensions;

public class TestResultOutputExtensionsTests : TestContainer
{
    public void SetOutputAndTracesShouldMoveEachCapturedStreamToItsResultProperty()
    {
        using TestContextImplementation testContext = CreateTestContext();
        Capture(testContext, "out", "err", "trace", "message");
        var result = new TestResult { LogOutput = "stale", LogError = "stale", DebugTrace = "stale", TestContextMessages = "stale" };

        result.SetOutputAndTraces(testContext, testContext);

        AssertOutput(result, "out", "err", "trace", "message");

        // Captured output is consumed, so it must not leak into a later result.
        var nextResult = new TestResult();
        nextResult.SetOutputAndTraces(testContext, testContext);

        AssertOutput(nextResult, string.Empty, string.Empty, string.Empty, string.Empty);
    }

    public void SetOutputAndTracesShouldPrefixCapturedStreamsWithInitializationOutput()
    {
        using TestContextImplementation testContext = CreateTestContext();
        Capture(testContext, "out", "err", "trace", "message");
        var result = new TestResult { LogOutput = "stale", LogError = "stale", DebugTrace = "stale", TestContextMessages = "stale" };

        result.SetOutputAndTraces(testContext, testContext, "initOut|", "initErr|", "initTrace|", "initMessage|");

        AssertOutput(result, "initOut|out", "initErr|err", "initTrace|trace", "initMessage|message");
    }

    public void AppendOutputAndTracesShouldAddCapturedStreamsAfterExistingOutput()
    {
        using TestContextImplementation testContext = CreateTestContext();
        Capture(testContext, "out", "err", "trace", "message");
        var result = new TestResult { LogOutput = "oldOut|", LogError = "oldErr|", DebugTrace = "oldTrace|", TestContextMessages = "oldMessage|" };

        result.AppendOutputAndTraces(testContext, testContext);
        result.AppendOutputAndTraces(testContext, testContext);

        AssertOutput(result, "oldOut|out", "oldErr|err", "oldTrace|trace", "oldMessage|message");
    }

    private static TestContextImplementation CreateTestContext()
        => new(new Mock<ITestMethod>().Object, null, new Dictionary<string, object?>(), null, null);

    private static void Capture(TestContextImplementation testContext, string output, string error, string trace, string message)
    {
        testContext.StandardOutputBuilder.Append(output);
        testContext.StandardErrorBuilder.Append(error);
        testContext.TraceBuilder.Append(trace);
        testContext.Write(message);
    }

    private static void AssertOutput(TestResult result, string? output, string? error, string? trace, string? messages)
    {
        result.LogOutput.Should().Be(output);
        result.LogError.Should().Be(error);
        result.DebugTrace.Should().Be(trace);
        result.TestContextMessages.Should().Be(messages);
    }
}
