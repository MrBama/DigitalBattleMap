using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalBattleMap.Utilities;

internal class GridTester
{
    private double score;
    private readonly double size;
    private readonly int[] rowIndexes;
    private readonly int[] columnIndexes;
    private readonly int[] frequentRowIndexes;
    private readonly int[] frequentColumnIndexes;
    private readonly int imageWidth;
    private readonly int imageHeight;
    private readonly int threshold;

    public GridTester(double size, int[] rowIndexes, int[] columnIndexes, int[] frequentRowIndexes, int[] frequentColumnIndexes, int imageWidth, int imageHeight, int threshold)
    {
        score = 0;
        this.size = size;
        this.rowIndexes = rowIndexes;
        this.columnIndexes = columnIndexes;
        this.frequentRowIndexes = frequentRowIndexes;
        this.frequentColumnIndexes = frequentColumnIndexes;
        this.imageWidth = imageWidth;
        this.imageHeight = imageHeight;
        this.threshold = threshold;
    }

    public double Size => size;

    /// <summary>
    /// X position (in pixels) of the top left corner of the first full grid square.
    /// </summary>
    public double Left { get; private set; }

    /// <summary>
    /// Y position (in pixels) of the top left corner of the first full grid square.
    /// </summary>
    public double Top { get; private set; }

    public double Score => score;

    public static GridTester FindBestGrid(int[] potentialSizes, int[] rowIndexes, int[] columnIndexes, int[] frequentRowIndexes, int[] frequentColumnIndexes, int imageWidth, int imageHeight, int threshold)
    {
        var grids = new List<GridTester>();

        // The actual grid pitch is rarely a whole number of pixels, so also try fractional sizes
        // (-0.5 to +0.5 pixels in steps of 0.05) around every potential size.
        var fractionalSizes = potentialSizes.Distinct().SelectMany(p => Enumerable.Range(-10, 21).Select(k => p + k * 0.05));
        foreach (var potentialSize in fractionalSizes)
        {
            var grid = new GridTester(potentialSize, rowIndexes, columnIndexes, frequentRowIndexes, frequentColumnIndexes, imageWidth, imageHeight, threshold);
            grids.Add(grid);
            grid.Test();
        }

        return grids.OrderByDescending(g => g.score).First();
    }



    public void Test()
    {
        int[] leftoverRowAlignments = frequentRowIndexes;
        var rowAlignmentTesters = new List<GridAlignmentTester>();
        for (int i = 0; i < leftoverRowAlignments.Length; i++)
        {
            var tester = new GridAlignmentTester(size, leftoverRowAlignments[i], rowIndexes, imageWidth, threshold);
            rowAlignmentTesters.Add(tester);
            tester.Test();
            leftoverRowAlignments = leftoverRowAlignments.Except(tester.GridIndexes.Except([leftoverRowAlignments[i]])).ToArray();
        }

        int[] leftoverColumnAlignments = frequentColumnIndexes;
        var columnAlignmentTesters = new List<GridAlignmentTester>();
        for (int i = 0; i < leftoverColumnAlignments.Length; i++)
        {
            var tester = new GridAlignmentTester(size, leftoverColumnAlignments[i], columnIndexes, imageHeight, threshold);
            columnAlignmentTesters.Add(tester);
            tester.Test();
            leftoverColumnAlignments = leftoverColumnAlignments.Except(tester.GridIndexes.Except([leftoverColumnAlignments[i]])).ToArray();
        }

        var bestRowAlignment = rowAlignmentTesters.OrderByDescending(ra => ra.Score).First();
        var bestColumnAlignment = columnAlignmentTesters.OrderByDescending(ca => ca.Score).First();

        score = bestRowAlignment.Score + bestColumnAlignment.Score;

        // Rows are scanned horizontally (x positions), columns are scanned vertically (y positions).
        Left = bestRowAlignment.FirstLinePosition;
        Top = bestColumnAlignment.FirstLinePosition;
    }
}

internal class GridAlignmentTester
{
    private double score;
    private readonly int[] indexes;
    private readonly int alignmentIndex;
    private readonly int[] gridIndexes;
    private readonly int totalImageSize;
    private readonly int threshold;

    public GridAlignmentTester(double size, int alignment, int[] indexes, int totalImageSize, int threshold)
    {
        Size = size;
        score = 0;
        alignmentIndex = alignment;
        this.indexes = indexes;
        this.totalImageSize = totalImageSize;
        this.threshold = threshold;

        // Keep the position fractional and round every line separately, so that the rounding error doesn't accumulate.
        var index = new List<int>();
        for (double i = alignmentIndex; i >= 0; i -= size)
        {
            index.Add((int)Math.Round(i));
        }
        for (double i = alignmentIndex + size; i < totalImageSize; i += size)
        {
            index.Add((int)Math.Round(i));
        }

        gridIndexes = index.Where(x => x < totalImageSize).Distinct().OrderBy(x => x).ToArray();
    }

    public double Size { get; }

    public double Score => score;

    public int[] GridIndexes => gridIndexes;

    public int AlignmentIndex => alignmentIndex;

    // Position of the first grid line inside the image, not rounded to whole pixels.
    public double FirstLinePosition => alignmentIndex - Math.Floor(alignmentIndex / Size) * Size;

    public void Test()
    {
        // Count how many scan lines have detected an edge at every position.
        var votes = new int[totalImageSize];
        foreach (var index in indexes)
        {
            votes[index]++;
        }

        // Exact matches have weight 3, matches 1 pixel off have weight 2, matches 2 pixels off have weight 1.
        double rawScore = 0;
        double totalWeight = 0;
        foreach (var index in gridIndexes)
        {
            for (int offset = -threshold; offset <= threshold; offset++)
            {
                var position = index + offset;
                if (position < 0 || position >= totalImageSize)
                {
                    continue;
                }

                var weight = (threshold + 1) - Math.Abs(offset);
                rawScore += weight * votes[position];
                totalWeight += weight;
            }
        }

        // Compare with the score that randomly placed edges would get. Without this, small sizes always win
        // because their many grid lines cover the entire image.
        var expectedScore = totalWeight * indexes.Length / totalImageSize;
        score = expectedScore > 0 ? (rawScore - expectedScore) / Math.Sqrt(expectedScore) : 0;
    }
}
