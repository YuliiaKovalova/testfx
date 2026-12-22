// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

extern alias ghactions;

using ghactions::Microsoft.Testing.Extensions.GitHubActionsReport;

namespace Microsoft.Testing.Extensions.UnitTests;

[TestClass]
public sealed class GitHubActionsDurationFormatTests
{
    [TestMethod]
    [DataRow(0, "0ms")]
    [DataRow(999, "999ms")]
    [DataRow(1_000, "1.00s")]
    [DataRow(1_500, "1.50s")]
    [DataRow(59_990, "59.99s")]
    [DataRow(60_000, "1m 00s")]
    [DataRow(3_599_000, "59m 59s")]
    [DataRow(3_600_000, "1h 00m 00s")]
    [DataRow(90_428_000, "25h 07m 08s")]
    public void FormatDuration_UsesExpectedUnitRegardlessOfCurrentCulture(int milliseconds, string expected)
    {
        CultureInfo originalCulture = CultureInfo.CurrentCulture;
        try
        {
            // A comma decimal separator must not leak into the markdown report.
            CultureInfo.CurrentCulture = new CultureInfo("fr-FR");

            string actual = GitHubActionsFailureDetails.FormatDuration(TimeSpan.FromMilliseconds(milliseconds));

            Assert.AreEqual(expected, actual);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }
}
