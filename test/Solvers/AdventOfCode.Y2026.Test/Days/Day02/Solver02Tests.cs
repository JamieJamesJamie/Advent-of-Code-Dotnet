// <copyright file="Solver02Tests.cs" company="JamieJamesJamie">
// Copyright (c) JamieJamesJamie. All rights reserved.
// </copyright>

namespace AdventOfCode.Y2026.Test.Days.Day02;

using AdventOfCode.Y2026.Days.Day02;

/// <summary>
/// Tests for <see cref="Solver02"/>.
/// </summary>
public class Solver02Tests : TestFixture
{
    /// <summary>
    /// Tests that <see cref="Solver02.Solve1"/> returns as expected.
    /// </summary>
    /// <param name="exampleIndex">Index of the example.</param>
    /// <param name="expected">The expected distance.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    [Arguments(1, 1)]
    [Arguments(2, 6)]
    [Arguments(3, 16)]
    [Arguments(4, 11)]
    [Arguments(5, 30)]
    [Arguments(6, 35)]
    [Arguments(7, 16)]
    [Arguments(8, 21)]
    [Arguments(9, 37)]
    [Arguments(10, 23)]
    public async Task Solve_1_ReturnsExpected(uint exampleIndex, uint expected) =>
        (
            await new Solver02(
                inputFilePath: this.InputFilePath(fileName: $"example{exampleIndex}")
            ).Solve_1()
        )
            .Should()
            .Be($"{expected}");

    /// <summary>
    /// Tests that <see cref="Solver02.Solve2"/> returns as expected.
    /// </summary>
    /// <param name="exampleIndex">Index of the example.</param>
    /// <param name="expected">The expected distance.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    [Arguments(1, 1)]
    [Arguments(2, 6)]
    [Arguments(3, 25)]
    [Arguments(4, 31)]
    [Arguments(5, 31)]
    [Arguments(6, 35)]
    [Arguments(7, 32)]
    [Arguments(8, 33)]
    [Arguments(9, 55)]
    [Arguments(10, 103)]
    public async Task Solve_2_ReturnsExpected(uint exampleIndex, uint expected) =>
        (
            await new Solver02(
                inputFilePath: this.InputFilePath(fileName: $"example{exampleIndex}")
            ).Solve_2()
        )
            .Should()
            .Be($"{expected}");
}
