// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

extern alias ghactions;

using ghactions::Microsoft.Testing.Extensions.GitHubActionsReport;

namespace Microsoft.Testing.Extensions.UnitTests;

[TestClass]
public sealed class GitHubActionsDurationFormattingTests
{
    [TestMethod]
    [DataRow(999L, "999ms")]
    [DataRow(1_000L, "1.00s")]
    [DataRow(60_000L, "1m 00s")]
    [DataRow(3_599_000L, "59m 59s")]
    [DataRow(3_600_000L, "1h 00m 00s")]
    [DataRow(90_123_000L, "25h 02m 03s")]
    public void FormatDuration_SelectsUnitsWithoutWrappingHoursAtOneDay(long milliseconds, string expected)
        => Assert.AreEqual(expected, GitHubActionsFailureDetails.FormatDuration(TimeSpan.FromMilliseconds(milliseconds)));
}
