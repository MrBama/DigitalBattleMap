using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;

namespace DigitalBattleMap.Utilities;

internal class GridDetection(GrayBitmap bitmap, Bitmap original)
{
    public GrayBitmap Bitmap { get; } = bitmap;

    public Bitmap Original { get; } = original;

    public static GridAlignmentResult? DetectGrid(Bitmap original)
    {
        ArgumentNullException.ThrowIfNull(original);

        var bitmap = new GrayBitmap(original);
        return new GridDetection(bitmap, original).Detect();
    }

    private GridAlignmentResult? Detect()
    {
        var sw = Stopwatch.StartNew();
        var random = new Random();

        // Select a set of randomly spaced lines on the image.
        // We want to analyse 50 lines vertically and horizontally.
        var rowIndexes = Enumerable.Range(0, 50).Select(i => Math.Min(Math.Max(0, (int)(i * Bitmap.Height / 50d) + random.Next(-2, 2)), Bitmap.Height - 1)).ToArray();
        var columnIndexes = Enumerable.Range(0, 50).Select(i => Math.Min(Math.Max(0, (int)(i * Bitmap.Width / 50d) + random.Next(-2, 2)), Bitmap.Width - 1)).ToArray();

        var rowDistances = ProcessPixels(rowIndexes, Bitmap.GetRow);
        var columnDistances = ProcessPixels(columnIndexes, Bitmap.GetColumn);

        var allDistances = rowDistances.Concat(columnDistances).ToList();
        if (allDistances.Count == 0)
        {
            return null;
        }

        var candidates = FindCandidateGridSizes(allDistances);

        if (candidates.Length == 0)
        {
            return null;
        }

        Debug.WriteLine("Candidate grid sizes:");

        foreach (var candidate in candidates)
        {
            Debug.WriteLine($"{candidate.GridSize}px " + $"({candidate.HistogramScore})");
        }

        var verticalProjection = BuildVerticalProjection(rowIndexes);
        var horizontalProjection = BuildHorizontalProjection(columnIndexes);
        var result = VerifyGrid(candidates, verticalProjection, horizontalProjection);

        Debug.WriteLine("Elapsed: " + sw.Elapsed.TotalMilliseconds + " ms");
        Debug.WriteLine($"Grid={result.GridSize}");
        Debug.WriteLine($"OffsetX={result.OffsetX}");
        Debug.WriteLine($"OffsetY={result.OffsetY}");
        Debug.WriteLine($"Projection={result.ProjectionScore}");
        Debug.WriteLine($"Intersection={result.IntersectionScore}");
        Debug.WriteLine($"Total={result.TotalScore}");

        return result.GridSize > 0 ? result : null;
    }

    private GridAlignmentResult VerifyGrid(GridCandidate[] candidates, int[] verticalProjection, int[] horizontalProjection)
    {
        GridAlignmentResult? best = null;

        foreach (var candidate in candidates)
        {
            int grid = candidate.GridSize;
            var (offsetX, scoreX) = FindBestOffset(verticalProjection, grid);
            var (offsetY, scoreY) = FindBestOffset(horizontalProjection, grid);
            long intersectionScore = CalculateIntersectionScore(verticalProjection, horizontalProjection, grid, offsetX, offsetY);
            long projectionScore = scoreX + scoreY;
            var result = new GridAlignmentResult(grid, offsetX, offsetY, projectionScore, intersectionScore);

            Debug.WriteLine(
                $"Grid={grid}, " +
                $"Offset=({offsetX},{offsetY}), " +
                $"Projection={projectionScore}, " +
                $"Intersection={intersectionScore}, " +
                $"Total={result.TotalScore}");

            if (best == null || result.TotalScore > best.TotalScore)
            {
                best = result;
            }
        }

        return best!;
    }

    private int[] ProcessPixels(int[] indexes, Func<int, byte[]> selectorFunc)
    {
        var distancesByRow = new int[indexes.Length][];
        var rowIndex = 0;
        foreach (var index in indexes)
        {
            var rawEdgeData = DetectEdges(selectorFunc(index));
            var edgeData = NormalizeEdgeData(rawEdgeData, Bitmap.LowerBounds, Bitmap.UpperBounds);
            var centers = GetCenters(edgeData);

            // Ignore noisy scan lines
            if (centers.Count < 5)
            {
                continue;
            }

            distancesByRow[rowIndex] = GetAdjacentDistances(centers).Where(d => d >= 20).ToArray();
            rowIndex++;
        }

        var rowsWithEdges = distancesByRow.Where(dr => dr != null).ToArray();
        if (rowsWithEdges.Length == 0)
        {
            return [];
        }

        var averageDistancesCount = rowsWithEdges.Average(dr => dr.Length);
        return rowsWithEdges.Where(dr => dr.Length < averageDistancesCount * 2).SelectMany(dr => dr).ToArray();
    }

    private int[] DetectEdges(byte[] pixels)
    {
        // Execute a modified Sobel operator with -2, 0, 2
        int[] rawDetection = new int[pixels.Length];
        for (int i = 0; i < rawDetection.Length; i++)
        {
            var previous = i > 0 ? pixels[i - 1] * -2 : 0;
            var next = i < pixels.Length - 1 ? pixels[i + 1] * 2 : 0;
            rawDetection[i] = Math.Abs(previous + next);
        }

        return rawDetection;
    }

    private byte[] NormalizeEdgeData(int[] edgeData, byte imageLowerBound, byte imageUpperBound)
    {
        ArgumentNullException.ThrowIfNull(edgeData);

        if (edgeData.Length == 0)
        {
            return [];
        }

        if (imageUpperBound <= imageLowerBound)
        {
            return new byte[edgeData.Length];
        }

        int expectedMaximumResponse = 2 * (imageUpperBound - imageLowerBound);
        var normalized = new byte[edgeData.Length];
        for (int i = 0; i < edgeData.Length; i++)
        {
            int response = Math.Abs(edgeData[i]);
            normalized[i] = (byte)Math.Clamp(response * 255L / expectedMaximumResponse, 0, 255);
        }

        const int minimumNormalizedThreshold = (int)(255 * 0.15d);
        int otsuThreshold = CalculateOtsuThreshold(normalized);
        int threshold = Math.Max(otsuThreshold, minimumNormalizedThreshold);
        for (int i = 0; i < normalized.Length; i++)
        {
            normalized[i] = normalized[i] >= threshold ? (byte)255 : (byte)0;
        }

        return normalized;
    }

    private static int CalculateOtsuThreshold(ReadOnlySpan<byte> values)
    {
        if (values.IsEmpty)
        {
            return 0;
        }

        Span<int> histogram = stackalloc int[256];
        for (int i = 0; i < values.Length; i++)
        {
            histogram[values[i]]++;
        }

        long totalWeightedValue = 0;
        for (int value = 0; value < histogram.Length; value++)
        {
            totalWeightedValue += (long)value * histogram[value];
        }

        int backgroundCount = 0;
        long backgroundWeightedValue = 0;
        double maximumVariance = double.MinValue;
        int bestThreshold = 0;

        for (int threshold = 0; threshold < histogram.Length; threshold++)
        {
            backgroundCount += histogram[threshold];
            if (backgroundCount == 0)
            {
                continue;
            }

            int foregroundCount = values.Length - backgroundCount;
            if (foregroundCount == 0)
            {
                break;
            }

            backgroundWeightedValue += (long)threshold * histogram[threshold];
            double backgroundMean = (double)backgroundWeightedValue / backgroundCount;
            double foregroundMean = (double)(totalWeightedValue - backgroundWeightedValue) / foregroundCount;
            double difference = backgroundMean - foregroundMean;
            double betweenClassVariance = (double)backgroundCount * foregroundCount * difference * difference;

            if (betweenClassVariance > maximumVariance)
            {
                maximumVariance = betweenClassVariance;
                bestThreshold = threshold;
            }
        }

        return bestThreshold;
    }

    private List<int> GetCenters(ReadOnlySpan<byte> data)
    {
        var centers = new List<int>();

        int i = 0;

        while (i < data.Length)
        {
            if (data[i] != 255)
            {
                i++;
                continue;
            }

            int start = i;

            while (i < data.Length && data[i] == 255)
                i++;

            int end = i - 1;

            // Left-center for even widths
            int center = (start + end) / 2;

            centers.Add(center);
        }

        return centers;
    }

    private IEnumerable<int> GetPairDistances(IReadOnlyList<int> centers, int tolerance = 2)
    {
        for (int i = 0; i < centers.Count; i++)
        {
            for (int j = Math.Max(i - tolerance, 0); j < i; j++)
            {
                yield return centers[i] - centers[j];
            }
        }
    }

    private int DetectGridSize(IReadOnlyList<int> centers, int minGrid = 5, int maxGrid = 100, int tolerance = 2)
    {
        int bestGrid = minGrid;
        double bestScore = double.MinValue;

        var distances = new List<int>();

        foreach (var d in GetPairDistances(centers))
        {
            distances.Add(d);
        }

        for (int candidate = minGrid; candidate <= maxGrid; candidate++)
        {
            double score = 0;

            foreach (int distance in distances)
            {
                int multiple = (int)Math.Round(
                    (double)distance / candidate);

                if (multiple < 1)
                {
                    continue;
                }

                int expected = multiple * candidate;
                int error = Math.Abs(distance - expected);
                if (error <= tolerance)
                {
                    score += 1.0;
                }
                else
                {
                    score -= error * 0.05;
                }
            }

            if (score > bestScore)
            {
                bestScore = score;
                bestGrid = candidate;
            }
        }

        return bestGrid;
    }

    private static int[] GetAdjacentDistances(IReadOnlyList<int> centers)
    {
        var distances = new List<int>();
        for (int i = 1; i < centers.Count; i++)
        {
            distances.Add(centers[i] - centers[i - 1]);
        }
        return distances.ToArray();
    }

    private static int EstimateGridSize(IReadOnlyCollection<int> distances, int tolerance = 2)
    {
        var histogram = distances
            .GroupBy(x => x)
            .Select(g => (Distance: g.Key, Count: g.Count()))
            .OrderBy(x => x.Distance)
            .ToList();

        int bestWeight = 0;
        double bestAverage = 0;

        foreach (var item in histogram)
        {
            int weight = 0;
            double weightedSum = 0;

            foreach (var other in histogram)
            {
                if (Math.Abs(other.Distance - item.Distance) <= tolerance)
                {
                    weight += other.Count;
                    weightedSum += other.Distance * other.Count;
                }
            }

            if (weight > bestWeight)
            {
                bestWeight = weight;
                bestAverage = weightedSum / weight;
            }
        }

        return (int)Math.Round(bestAverage);
    }

    private static GridCandidate[] FindCandidateGridSizes(IReadOnlyCollection<int> distances, int tolerance = 2, int take = 10)
    {
        var histogram = distances.GroupBy(x => x).Select(g => (Distance: g.Key, Count: g.Count())).OrderBy(x => x.Distance).ToList();

        var candidates = new List<GridCandidate>();

        foreach (var item in histogram)
        {
            int weight = 0;
            double weightedSum = 0;

            foreach (var other in histogram)
            {
                if (Math.Abs(other.Distance - item.Distance) <= tolerance)
                {
                    weight += other.Count;
                    weightedSum += other.Distance * other.Count;
                }
            }

            candidates.Add(new GridCandidate((int)Math.Round(weightedSum / weight), weight));
        }

        return candidates
            .GroupBy(x => x.GridSize)
            .Select(g => g.OrderByDescending(x => x.HistogramScore).First())
            .OrderByDescending(x => x.HistogramScore)
            .Take(take)
            .ToArray();
    }

    private static long CalculateIntersectionScore(int[] verticalProjection, int[] horizontalProjection, int gridSize, int offsetX, int offsetY, int tolerance = 2)
    {
        long score = 0;
        for (int x = offsetX; x < verticalProjection.Length; x += gridSize)
        {
            int verticalStrength = 0;
            for (int ix = Math.Max(0, x - tolerance); ix <= Math.Min(verticalProjection.Length - 1, x + tolerance); ix++)
            {
                verticalStrength = Math.Max(verticalStrength, verticalProjection[ix]);
            }

            for (int y = offsetY; y < horizontalProjection.Length; y += gridSize)
            {
                int horizontalStrength = 0;
                for (int iy = Math.Max(0, y - tolerance); iy <= Math.Min(horizontalProjection.Length - 1, y + tolerance); iy++)
                {
                    horizontalStrength = Math.Max(horizontalStrength, horizontalProjection[iy]);
                }

                score += (long)verticalStrength * horizontalStrength;
            }
        }

        return score;
    }

    private int[] BuildVerticalProjection(int[] rowIndexes)
    {
        int[] projection = new int[Bitmap.Width];
        foreach (var row in rowIndexes)
        {
            var edges = NormalizeEdgeData(DetectEdges(Bitmap.GetRow(row)), Bitmap.LowerBounds, Bitmap.UpperBounds);
            for (int x = 0; x < edges.Length; x++)
            {
                if (edges[x] == 255)
                {
                    projection[x]++;
                }
            }
        }

        return projection;
    }

    private int[] BuildHorizontalProjection(int[] columnIndexes)
    {
        int[] projection = new int[Bitmap.Height];
        foreach (var column in columnIndexes)
        {
            var edges = NormalizeEdgeData(DetectEdges(Bitmap.GetColumn(column)), Bitmap.LowerBounds, Bitmap.UpperBounds);
            for (int y = 0; y < edges.Length; y++)
            {
                if (edges[y] == 255)
                {
                    projection[y]++;
                }
            }
        }

        return projection;
    }

    private static (int Offset, long Score) FindBestOffset(IReadOnlyList<int> projection, int gridSize, int searchRadius = 2)
    {
        int bestOffset = 0;
        long bestScore = long.MinValue;
        for (int offset = 0; offset < gridSize; offset++)
        {
            long score = 0;
            for (int pos = offset; pos < projection.Count; pos += gridSize)
            {
                int strongest = 0;
                for (int i = Math.Max(0, pos - searchRadius); i <= Math.Min(projection.Count - 1, pos + searchRadius); i++)
                {
                    strongest = Math.Max(strongest, projection[i]);
                }

                score += strongest;
            }

            if (score > bestScore)
            {
                bestScore = score;
                bestOffset = offset;
            }
        }

        return (bestOffset, bestScore);
    }

    private static long CalculateGridScore(IReadOnlyList<int> projection, int gridSize, out int bestOffset)
    {
        var result = FindBestOffset(projection, gridSize);
        bestOffset = result.Offset;
        return result.Score;
    }

    private (int GridSize, int OffsetX, int OffsetY) VerifyGrid(int estimatedGrid, int[] verticalProjection, int[] horizontalProjection)
    {
        long bestScore = long.MinValue;
        int bestGrid = estimatedGrid;
        int bestOffsetX = 0;
        int bestOffsetY = 0;

        for (int grid = estimatedGrid - 5; grid <= estimatedGrid + 5; grid++)
        {
            if (grid < 5)
            {
                continue;
            }

            long scoreX = CalculateGridScore(verticalProjection, grid, out int offsetX);
            long scoreY = CalculateGridScore(horizontalProjection, grid, out int offsetY);
            long score = scoreX + scoreY;
            if (score > bestScore)
            {
                bestScore = score;
                bestGrid = grid;
                bestOffsetX = offsetX;
                bestOffsetY = offsetY;
            }
        }

        return (bestGrid, bestOffsetX, bestOffsetY);
    }

    private void DrawGridOverlay(int gridSize, int offsetX, int offsetY)
    {
        using (var g = Graphics.FromImage(Original))
        using (var pen = new Pen(Color.Red, 2))
        {
            for (int x = offsetX; x < Original.Width; x += gridSize)
            {
                g.DrawLine(pen, x, 0, x, Original.Height);
            }

            for (int y = offsetY; y < Original.Height; y += gridSize)
            {
                g.DrawLine(pen, 0, y, Original.Width, y);
            }
        }

        //Original.Save("C:\\Temp\\image.png");
    }

    public record GridCandidate(int GridSize, double HistogramScore);

    public record GridAlignmentResult(int GridSize, int OffsetX, int OffsetY, long ProjectionScore, long IntersectionScore)
    {
        public long TotalScore => ProjectionScore + (IntersectionScore * 5);
    }
}
