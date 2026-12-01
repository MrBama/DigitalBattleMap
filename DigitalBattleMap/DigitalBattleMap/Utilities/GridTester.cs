using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Media;

namespace DigitalBattleMap.Utilities;

internal class GridTester
{
    private int score;
    private readonly int size;
    private readonly int[] rowIndexes;
    private readonly int[] columnIndexes;
    private readonly int[] frequentRowIndexes;
    private readonly int[] frequentColumnIndexes;
    private readonly int imageWidth;
    private readonly int imageHeight;

    public GridTester(int size, int[] rowIndexes, int[] columnIndexes, int[] frequentRowIndexes, int[] frequentColumnIndexes, int imageWidth, int imageHeight)
    {
        score = 0;
        this.size = size;
        this.rowIndexes = rowIndexes;
        this.columnIndexes = columnIndexes;
        this.frequentRowIndexes = frequentRowIndexes;
        this.frequentColumnIndexes = frequentColumnIndexes;
        this.imageWidth = imageWidth;
        this.imageHeight = imageHeight;
    }

    public int Score => score;

    public static GridTester FindBestGrid(int[] potentialSizes, int[] rowIndexes, int[] columnIndexes, int[] frequentRowIndexes, int[] frequentColumnIndexes, int imageWidth, int imageHeight)
    {
        var grids = new List<GridTester>();
        foreach (var potentialSize in potentialSizes)
        {
            var grid = new GridTester(potentialSize, rowIndexes, columnIndexes, frequentRowIndexes, frequentColumnIndexes, imageWidth, imageHeight);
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
            var tester = new GridAlignmentTester(size, leftoverRowAlignments[i], rowIndexes, imageWidth);
            rowAlignmentTesters.Add(tester);
            tester.Test();
            leftoverRowAlignments = leftoverRowAlignments.Except(tester.GridIndexes.Except([leftoverRowAlignments[i]])).ToArray();
        }

        int[] leftoverColumnAlignments = frequentColumnIndexes;
        var columnAlignmentTesters = new List<GridAlignmentTester>();
        for (int i = 0; i < leftoverColumnAlignments.Length; i++)
        {
            var tester = new GridAlignmentTester(size, leftoverColumnAlignments[i], columnIndexes, imageHeight);
            columnAlignmentTesters.Add(tester);
            tester.Test();
            leftoverColumnAlignments = leftoverColumnAlignments.Except(tester.GridIndexes.Except([leftoverColumnAlignments[i]])).ToArray();
        }

        var bestRowAlignment = rowAlignmentTesters.OrderByDescending(ra => ra.Score).First();
        var bestColumnAlignment = columnAlignmentTesters.OrderByDescending(ca => ca.Score).First();

        score = bestRowAlignment.Score + bestColumnAlignment.Score;
    }
}

internal class GridAlignmentTester
{
    private int score;
    private readonly int[] indexes;
    private readonly int alignmentIndex;
    private readonly int[] gridIndexes;

    public GridAlignmentTester(int size, int alignment, int[] indexes, int totalImageSize)
    {
        Size = size;
        score = 0;
        alignmentIndex = alignment;
        this.indexes = indexes;

        var index = new List<int>();
        for (int i = alignmentIndex; i >= 0; i -= size)
        {
            index.Add(i);
        }
        for (int i = alignmentIndex; i < totalImageSize; i += size)
        {
            index.Add(i);
        }

        gridIndexes = index.Distinct().OrderBy(x => x).ToArray();
    }

    public int Size {get;}

    public int Score => score;

    public int[] GridIndexes => gridIndexes;

    public int AlignmentIndex => alignmentIndex;

    public void Test()
    {
        score = 0;
        var leftoverIndexes = indexes.ToList();
        foreach (var index in gridIndexes)
        {
            var exactMatch = leftoverIndexes.Where(x => x - index == 0).ToList();
            score += exactMatch.Count * 3;
            var closeMatch = leftoverIndexes.Where(x => Math.Abs(x - index) == 1).ToList();
            score += closeMatch.Count * 2;
            var farMatch = leftoverIndexes.Where(x => Math.Abs(x - index) == 2).ToList();
            score += farMatch.Count * 1;

            leftoverIndexes = leftoverIndexes.Except(exactMatch).Except(closeMatch).Except(farMatch).ToList();

            if (exactMatch.Count == 0 && closeMatch.Count == 0 && farMatch.Count == 0)
            {
                score -= 10;
            }
        }

        //score -= leftoverIndexes.Count;
    }
}
