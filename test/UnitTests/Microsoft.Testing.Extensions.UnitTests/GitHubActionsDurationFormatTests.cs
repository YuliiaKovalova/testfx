// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

extern alias ghactions;

using ghactions::Microsoft.Testing.Extensions.GitHubActionsReport;

namespace Microsoft.Testing.Extensions.UnitTests;

[TestClass]
public sealed class GitHubActionsDurationFormatTests
{
    [TestMethod]
    [DataRow(0L, "0ms")]
    [DataRow(9_999_999L, "999ms")]
    [DataRow(TimeSpan.TicksPerSecond, "1.00s")]
    [DataRow(595 * TimeSpan.TicksPerSecond / 10, "59.50s")]
    [DataRow(TimeSpan.TicksPerMinute, "1m 00s")]
    [DataRow(TimeSpan.TicksPerHour - TimeSpan.TicksPerSecond, "59m 59s")]
    [DataRow(TimeSpan.TicksPerHour, "1h 00m 00s")]
    [DataRow((25 * TimeSpan.TicksPerHour) + (2 * TimeSpan.TicksPerMinute) + (3 * TimeSpan.TicksPerSecond), "25h 02m 03s")]
    public void FormatDuration_UsesExpectedUnitBucket(long ticks, string expected)
        => Assert.AreEqual(expected, GitHubActionsFailureDetails.FormatDuration(TimeSpan.FromTicks(ticks)));
}
