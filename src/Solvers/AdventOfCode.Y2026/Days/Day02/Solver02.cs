// <copyright file="Solver02.cs" company="JamieJamesJamie">
// Copyright (c) JamieJamesJamie. All rights reserved.
// </copyright>

namespace AdventOfCode.Y2026.Days.Day02;

using System.Collections.Frozen;
using AdventOfCode.Common.Extensions;

/// <summary>
/// Solver for day 2.
/// </summary>
internal sealed class Solver02 : BaseSolver<int>
{
    private const string Waypoints = "roygbv";

    // private const string MaximumDistanceWaypoints = "rvbgyo";
    private static readonly string MaximumDistanceWaypointsCalculated = new([
        .. Waypoints.OrderByDescending(waypoint =>
        {
            int index = Waypoints.IndexOf(waypoint, StringComparison.Ordinal) % Waypoints.Length;
            return index == 0 ? Waypoints.Length : index;
        }),
    ]);

    private static readonly FrozenDictionary<char, int> WaypointIndices = Waypoints
        .Select((waypoint, index) => new KeyValuePair<char, int>(waypoint, index))
        .ToFrozenDictionary();

    private readonly string input;

    /// <summary>
    /// Initializes a new instance of the <see cref="Solver02"/> class.
    /// </summary>
    public Solver02()
        : this(null) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Solver02"/> class.
    /// </summary>
    /// <param name="inputFilePath">The expected input file path.</param>
    public Solver02(string? inputFilePath)
        : base(inputFilePath) =>
        this.input = File.ReadAllLines(this.InputFilePath).FirstOrDefault() ?? string.Empty;

    /// <inheritdoc/>
    protected override int Solve1() =>
        // this.Solve1_WithDictionary();
        Solve_WithEnumerableRange(this.input);

    /// <inheritdoc/>
    protected override int Solve2() =>
        Solve_WithEnumerableRange(
            this.input.OrderBy(waypoint =>
                MaximumDistanceWaypointsCalculated.IndexOf(waypoint, StringComparison.Ordinal)
            )
        );

    private static int Solve_WithEnumerableRange(IEnumerable<char> waypoints) =>
        waypoints.Aggregate(0, (index, waypoint) =>
            Enumerable
                .Range(index + 1, Waypoints.Length)
                .First(distance => Waypoints[distance % Waypoints.Length] == waypoint)
        );

    private int Solve1_WithDictionary() =>
        new List<string>() { $"r{this.input}", this.input }
            .Zip()
            .Select(waypointPair =>
                (
                    (
                        (
                            WaypointIndices[waypointPair.ElementAt(1)]
                            - WaypointIndices[waypointPair.ElementAt(0)]
                        ) % WaypointIndices.Count
                    ) + WaypointIndices.Count
                ) % WaypointIndices.Count
            )
            .Select(distance => distance == 0 ? WaypointIndices.Count : distance)
            .Sum();
}
