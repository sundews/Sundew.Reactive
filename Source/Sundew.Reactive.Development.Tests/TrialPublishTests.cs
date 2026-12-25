// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrialPublishTests.cs" company="Sundews">
// Copyright (c) Sundews. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Sundew.Reactive.Development.Tests;

using System;
using System.IO;
using System.Threading.Tasks;

public class TrialPublishTests
{
    [Test]
    public async Task Release_When_ThePublishFailsOnce_Then_ARerunShouldPublishTheSameVersion()
    {
        // The publish step runs spt push for each line, so this one fails the step after the package was uploaded.
        if (Environment.GetEnvironmentVariable("GITHUB_REF") == "refs/tags/release" && Environment.GetEnvironmentVariable("GITHUB_RUN_ATTEMPT") == "1")
        {
            var packages = Path.Combine(Environment.GetEnvironmentVariable("GITHUB_WORKSPACE")!, "Source", "logs", "packages.push");
            await File.AppendAllTextAsync(packages, "Trial=\"--no-such-option\"=0" + Environment.NewLine);
        }
    }
}
