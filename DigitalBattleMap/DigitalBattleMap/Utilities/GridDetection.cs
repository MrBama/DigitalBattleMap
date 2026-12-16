using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace DigitalBattleMap.Utilities;

internal readonly record struct OrientedEdge(int Gx, int Gy, double Magnitude)
{
    public bool IsVerticalEdge(double dominanceRatio = 1.5)
    {
        return Math.Abs(Gx) >= Math.Abs(Gy) * dominanceRatio;
    }

    public bool IsHorizontalEdge(double dominanceRatio = 1.5)
    {
        return Math.Abs(Gy) >= Math.Abs(Gx) * dominanceRatio;
    }
}

internal class GridCandidate
{
    private readonly Dictionary<GridCandidateSource, int> observations;
    private readonly List<int> uniqueValues;

    public GridCandidate(int size)
    {
        Size = size;
        uniqueValues = new();
        observations = new()
        {
            {GridCandidateSource.Distance, 0 },
            {GridCandidateSource.RowIndex, 0 },
            {GridCandidateSource.ColumnIndex, 0 },
        };
    }

    public int Size { get; }

    public int[] Sizes => uniqueValues.ToArray();

    public double Score { get; private set; }

    public double Consistency { get; private set; }

    public int Observations => observations.Count;

    public bool ObservedEverywhere => observations.Values.All(v => v > 0);

    public void Add(int value, GridCandidateSource source)
    {
        if (observations.ContainsKey(source))
        {
            observations[source] += 1;
        }
        else
        {
            observations.Add(source, 1);
        }

        if (!uniqueValues.Contains(value))
        {
            uniqueValues.Add(value);
        }

        double spread = uniqueValues.Max() - uniqueValues.Min();
        Consistency = 1.0d / (spread + 1);
        Score = (observations[GridCandidateSource.Distance] + observations[GridCandidateSource.RowIndex] * 2 + observations[GridCandidateSource.ColumnIndex] * 2) * Consistency;
    }

    public enum GridCandidateSource
    {
        Distance,
        RowIndex,
        ColumnIndex,
    }
}

internal class GridDetection(GrayBitmap bitmap, Bitmap original)
{
    public GrayBitmap Bitmap { get; } = bitmap;

    public Bitmap Original { get; } = original;

    public static RectangleF? DetectGrid(Bitmap original)
    {
        ArgumentNullException.ThrowIfNull(original);

        var bitmap = new GrayBitmap(original);
        return new GridDetection(bitmap, original).Detect();
    }

    private RectangleF? Detect()
    {
        // Select a set of randomly spaced lines on the image.
        // We want to analyse 50 lines vertically and horizontally.
        var rowIndexes = GetSamplingIndexes(Bitmap.Height, 50);
        var columnIndexes = GetSamplingIndexes(Bitmap.Width, 50);

        var rowEdges = rowIndexes.Select(r => ProcessScanLine(r, Bitmap.GetRow)).ToArray();
        var columnEdges = columnIndexes.Select(c => ProcessScanLine(c, Bitmap.GetColumn, false)).ToArray();

        var usefulMagnitudes = rowEdges.Concat(columnEdges).SelectMany(e => e).Where(oe => (oe.IsVerticalEdge() || oe.IsHorizontalEdge()) && oe.Magnitude > 0).Select(oe => oe.Magnitude).ToArray();
        var (lowMagnitude, highMagnitude) = CalcualteMagnitudeThreshold(usefulMagnitudes);

        // Update edges so that they are binary
        var rowEdgesBinary = ThresholdEdges(rowEdges, lowMagnitude, highMagnitude, e => e.IsVerticalEdge());
        var columnEdgesBinary = ThresholdEdges(columnEdges, lowMagnitude, highMagnitude, e => e.IsHorizontalEdge());

        // Update edges so that every detected edge is a single pixel
        var rowEdgeIndexes = FindEdgeCentres(rowEdgesBinary);
        var columnEdgeIndexes = FindEdgeCentres(columnEdgesBinary);

        // Calculate the distances between edges
        var distances = GetEdgeDistances(rowEdgeIndexes).Concat(GetEdgeDistances(columnEdgeIndexes)).ToArray();

        // Create candidates by combining the distances.
        var gridCandidates = new Dictionary<int, GridCandidate>();
        GetGridCandidates(distances, 2, gridCandidates, GridCandidate.GridCandidateSource.Distance);

        // Find the frequent occurring indexes (row or column) and apply then to the candidates.
        var rowMostFrequentIndexes = FindFrequentEdgeIndexes(gridCandidates, rowEdgeIndexes, GridCandidate.GridCandidateSource.RowIndex);
        var columnMostFrequentIndexes = FindFrequentEdgeIndexes(gridCandidates, columnEdgeIndexes, GridCandidate.GridCandidateSource.ColumnIndex);

        // Noise can give candidates with a small size (for example 2) a large score. Only explore then further if there are no larger candidates.
        var hasLargeSizeCandidates = gridCandidates.Any(gc => gc.Value.Size >= 10 && gc.Value.ObservedEverywhere);
        var hasExtremeCellCountCandidates = gridCandidates.Values.Any(gc => gc.ObservedEverywhere && (!hasLargeSizeCandidates || gc.Size >= 10) && Bitmap.Width / gc.Size < 100 && Bitmap.Width / gc.Size >= 10);
        var gridsToTest = gridCandidates.Values
            .Where(gc => gc.ObservedEverywhere && (!hasLargeSizeCandidates || gc.Size >= 10))
            .Where(gc => !hasExtremeCellCountCandidates || (Bitmap.Width / gc.Size < 100 && Bitmap.Width / gc.Size >= 10))
            .OrderByDescending(gc => gc.Score)
            .Take(10)
            .ToList();

        // Try to match edge detection findings (indexes) with the expected indexes of a grid calculated by the bucket size.
        var rowIndexesFlat = rowEdgeIndexes.SelectMany(ri => ri).ToArray();
        var columnIndexesFlat = columnEdgeIndexes.SelectMany(ci => ci).ToArray();
        var grids = new List<GridTester>();

        foreach (var candidate in gridsToTest)
        {
            var grid = GridTester.FindBestGrid(candidate.Sizes, rowIndexesFlat, columnIndexesFlat, rowMostFrequentIndexes, columnMostFrequentIndexes, Bitmap.Width, Bitmap.Height, 2);
            grids.Add(grid);
        }

        // Calculate if the width of the grid lines has thrown off the grid detection.
        // For example: a grid with 200px squares, might have 5px grid lines. A grid with size 5 is equal in occurring as a grid with size 200.
        var currentGridCount = grids.Count;
        for (int i = 0; i < currentGridCount; i++)
        {
            if (GetAdjustedGridSize(grids[i].Size, grids[i].Left, out var gridSize, out var threshold))
            {
                var grid = GridTester.FindBestGrid([(int)gridSize], rowIndexesFlat, columnIndexesFlat, rowMostFrequentIndexes, columnMostFrequentIndexes, Bitmap.Width, Bitmap.Height, (int)threshold);
                grids.Add(grid);
            }
        }

        // Put the grid with the best score as the result of grid detection.
        grids = grids.OrderByDescending(g => g.Score).ToList();

        var bestGrid = grids.First();
        return new RectangleF((float)bestGrid.Left, (float)bestGrid.Top, (float)bestGrid.Size, (float)bestGrid.Size);
    }

    private int[] GetSamplingIndexes(int size, int count)
    {
        var random = new Random();
        var sampleSize = (double)size / count;
        return Enumerable.Range(0, count).Select(i => Math.Min(Math.Max(1, (int)(sampleSize * i + random.Next(-5, 5))), size - 2)).ToArray();
    }

    private OrientedEdge[] ProcessScanLine(int index, Func<int, byte[]> selector, bool horizontal = true)
    {
        var currentLine = selector(index);
        var previousLine = selector(index - 1);
        var nextLine = selector(index + 1);

        var orientedEdges = new OrientedEdge[currentLine.Length];
        var kernel = new List<int>();
        int[] opX = [-1, -2, -1, 0, 0, 0, 1, 2, 1];
        int[] opY = [-1, 0, 1, -2, 0, 2, -1, 0, 1];
        for (int i = 0; i < currentLine.Length; i++)
        {
            if (kernel.Count == 0)
            {
                kernel.AddRange([0, 0, 0]);

                kernel.Add(previousLine[i]);
                kernel.Add(currentLine[i]);
                kernel.Add(nextLine[i]);
            }

            if (i == currentLine.Length - 1)
            {
                kernel.AddRange([0, 0, 0]);
            }
            else
            {
                kernel.Add(previousLine[i + 1]);
                kernel.Add(currentLine[i + 1]);
                kernel.Add(nextLine[i + 1]);
            }

            if (kernel.Count == 12)
            {
                kernel.RemoveRange(0, 3);
            }

            int gx = 0, gy = 0;
            for (int j = 0; j < 9; j++)
            {
                gx += opX[j] * kernel[j];
                gy += opY[j] * kernel[j];
            }
            var magnitude = Math.Sqrt(gx * gx + gy * gy);

            if (horizontal)
            {
                orientedEdges[i] = new(gx, gy, magnitude);
            }
            else
            {
                orientedEdges[i] = new(gy, gx, magnitude);
            }
        }

        return orientedEdges;
    }

    private (double low, double high) CalcualteMagnitudeThreshold(double[] magnitudes)
    {
        var highPercentile = 0.8d;
        var lowPercentile = 0.6d;
        Array.Sort(magnitudes);

        int index = (int)Math.Round((magnitudes.Length - 1) * highPercentile);

        double highThreshold = magnitudes[index];
        double lowThreshold = highThreshold * lowPercentile;

        return (lowThreshold, highThreshold);
    }

    private byte[][] ThresholdEdges(OrientedEdge[][] edges, double lowThreshold, double highThreshold, Func<OrientedEdge, bool> directionSelector)
    {
        // Threshold edges with the canny method. 
        // >= highThreshold is 'include always'
        // >= lowThreshold is 'include when connected to high'

        var completedEdges = new List<byte[]>();

        foreach (var edge in edges)
        {
            var bytes = new byte[edge.Length];
            for (int i = 0; i < edge.Length; i++)
            {
                if (edge[i].Magnitude >= highThreshold && directionSelector(edge[i]))
                {
                    bytes[i] = 255;
                }
                else if (edge[i].Magnitude >= lowThreshold && i > 0 && bytes[i - 1] == 255 && directionSelector(edge[i]))
                {
                    bytes[i] = 255;
                }
                else if (edge[i].Magnitude >= lowThreshold && directionSelector(edge[i]))
                {
                    bytes[i] = 1;
                }
                else
                {
                    bytes[i] = 0;
                }
            }

            for (int i = bytes.Length - 2; i >= 0; i--)
            {
                if (bytes[i] == 1 && bytes[i + 1] == 255)
                {
                    bytes[i] = 255;
                }
                else if (bytes[i] == 1)
                {
                    bytes[i] = 0;
                }
            }

            completedEdges.Add(bytes);
        }

        return completedEdges.ToArray();
    }

    private int[][] FindEdgeCentres(byte[][] edges)
    {
        var edgeIndexes = new List<int[]>();
        for (int index = 0; index < edges.Length; index++)
        {
            var startIndex = -1;
            var indexes = new List<int>();
            for (int i = 0; i < edges[index].Length; i++)
            {
                if (edges[index][i] == 255 && startIndex == -1)
                {
                    startIndex = i;
                }
                else if (startIndex >= 0 && edges[index][i] == 0)
                {
                    var length = i - startIndex;
                    edges[index][startIndex + length / 2] = 255;
                    indexes.Add(startIndex + length / 2);
                    startIndex = -1;
                }

                if (edges[index][i] == 255)
                {
                    edges[index][i] = 0;
                }
            }

            if (startIndex >= 0)
            {
                var length = edges[index].Length - startIndex;
                edges[index][startIndex + length / 2] = 255;
                indexes.Add(startIndex + length / 2);
            }

            edgeIndexes.Add(indexes.ToArray());
        }

        return edgeIndexes.ToArray();
    }

    private int[] GetEdgeDistances(int[][] edges)
    {
        var distances = new List<int>();
        foreach (var edge in edges)
        {
            if (edge.Length >= 2)
            {
                for (int i = 1; i < edge.Length; i++)
                {
                    distances.Add(edge[i] - edge[i - 1]);
                }
            }
        }

        return distances.ToArray();
    }

    private void GetGridCandidates(int[] values, int threshold, Dictionary<int, GridCandidate> candidates, GridCandidate.GridCandidateSource source)
    {
        var sorted = values.OrderBy(x => x).ToArray();
        GridCandidate? current = null;
        for (int i = 0; i < sorted.Length; i++)
        {
            if (current == null || (Math.Abs(current.Size - sorted[i]) > threshold))
            {
                current = GetOrCreateGridCandidate(sorted[i], candidates, threshold);
                current.Add(sorted[i], source);
            }
            else
            {
                current.Add(sorted[i], source);
            }
        }
    }

    private int[] FindFrequentEdgeIndexes(Dictionary<int, GridCandidate> candidates, int[][] edgeIndexes, GridCandidate.GridCandidateSource source)
    {
        var indexFrequency = edgeIndexes.SelectMany(ei => ei).GroupBy(ei => ei).ToDictionary(k => k.Key, v => v.Count());
        var top10Percent = indexFrequency.Select(v => v.Value).OrderByDescending(v => v).Take((int)Math.Ceiling(indexFrequency.Count * 0.1d)).Average();
        var mostOccuringIndexes = indexFrequency.OrderByDescending(v => v.Value).TakeWhile(v => v.Value >= top10Percent).Select(v => v.Key).OrderBy(x => x).ToArray();

        var distances = new List<int>();
        for (int i = 1; i < mostOccuringIndexes.Length; i++)
        {
            distances.Add(mostOccuringIndexes[i] - mostOccuringIndexes[i - 1]);
        }

        GetGridCandidates(distances.ToArray(), 4, candidates, source);
        return mostOccuringIndexes;
    }

    private GridCandidate GetOrCreateGridCandidate(int size, Dictionary<int, GridCandidate> candidates, int threshold)
    {
        if (candidates.TryGetValue(size, out var existing))
        {
            return existing;
        }

        foreach (var candidate in candidates.Values)
        {
            if (Math.Abs(candidate.Size - size) <= threshold)
            {
                return candidate;
            }
        }

        var newCandidate = new GridCandidate(size);
        candidates.Add(size, newCandidate);
        return newCandidate;
    }

    private bool GetAdjustedGridSize(double size, double left, out double gridSize, out double threshold)
    {
        var adjustedWidth = Bitmap.Width - left;
        var adjustedCellCount = Math.Floor(adjustedWidth / size);
        var adjustedLineWidth = (adjustedWidth - (adjustedCellCount * size)) / adjustedCellCount;

        if (Math.Floor(adjustedLineWidth) > 0d)
        {
            gridSize = size + adjustedLineWidth;
            threshold = adjustedLineWidth;
            return true;
        }

        var cellCount = Math.Floor(Bitmap.Width / size);
        var lineWidth = (Bitmap.Width - (cellCount * size)) / cellCount;

        if (Math.Floor(lineWidth) > 0d)
        {
            gridSize = size + lineWidth;
            threshold = lineWidth;
            return true;
        }

        gridSize = 0;
        threshold = 0;
        return false;
    }
}
