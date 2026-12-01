// <copyright file="Solver01.cs" company="JamieJamesJamie">
// Copyright (c) JamieJamesJamie. All rights reserved.
// </copyright>

namespace AdventOfCode.Y2026.Days.Day01;

using AdventOfCode.Common.Extensions;

/// <summary>
/// Solver for day 1.
/// </summary>
internal sealed class Solver01 : BaseSolver<int>
{
    private readonly IOrderedEnumerable<KeyValuePair<int, int>> ids;

    /// <summary>
    /// Initializes a new instance of the <see cref="Solver01"/> class.
    /// </summary>
    public Solver01()
        : this(null) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Solver01"/> class.
    /// </summary>
    /// <param name="inputFilePath">The expected input file path.</param>
    public Solver01(string? inputFilePath)
        : base(inputFilePath) =>
        this.ids = (ParsedFile.ReadAllGroupsOfLines<int>(this.InputFilePath).FirstOrDefault() ?? [])
            .CountBy(id => id)
            .OrderBy(id => id.Value);

    /// <inheritdoc/>
    protected override int Solve1() => this.ids.TakeLast(3).Product(id => id.Key);

    /// <inheritdoc/>
    protected override int Solve2() => this.ids.Take(3).Product(id => id.Key);
}
