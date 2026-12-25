// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrialTests.cs" company="Sundews">
// Copyright (c) Sundews. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Sundew.Reactive.Development.Tests;

using System;
using System.Threading.Tasks;

public class TrialTests
{
    [Test]
    public Task Release_When_TheTestsFail_Then_NothingShouldBePublished()
    {
        throw new InvalidOperationException("This test fails on purpose, to try out the release pipeline.");
    }
}
