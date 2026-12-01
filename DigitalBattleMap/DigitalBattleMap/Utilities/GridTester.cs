using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DigitalBattleMap.Utilities;

internal class GridTester
{
    private int score;
    private readonly int size;
    private readonly int[][] rowIndexes;
    private readonly int[][] columnIndexes;
    private readonly int rowAlignmentIndex;
    private readonly int columnAlignmentIndex;
    private readonly int[] gridRowIndexes;
    private readonly int[] gridColumnIndexes;

    public GridTester(int size, int[][] rowIndexes, int[][] columnIndexes, int rowAlignmentIndex, int columnAlignmentIndex, int imageWidth, int imageHeight)
    {
        score = 0;
        this.size = size;
        this.rowIndexes = rowIndexes;
        this.columnIndexes = columnIndexes;
        this.rowAlignmentIndex = rowAlignmentIndex;
        this.columnAlignmentIndex = columnAlignmentIndex;

        var rowIndex = new List<int>();
        for (int i = rowAlignmentIndex; i >= 0; i -= size)
        {
            rowIndex.Add(i);
        }
        for (int i = rowAlignmentIndex; i < imageWidth; i += size)
        {
            rowIndex.Add(i);
        }

        gridRowIndexes = rowIndex.Distinct().OrderBy(x => x).ToArray();
        gridColumnIndexes = [];
    }

    public static void FindBestGrid(int[] potentialSizes, int[][] rowIndexes, int[][] columnIndexes, int[] frequentRowIndexes, int[] frequentColumnIndexes, int imageWidth, int imageHeight)
    {
        var grids = new List<GridTester>();
        foreach (var potentialSize in potentialSizes)
        {
            int[] leftoverRowAlignments = frequentRowIndexes;
            int[] leftoverColumnAlignments = frequentColumnIndexes;
            for (int i = 0; i < leftoverRowAlignments.Length; i++)
            {
                for (int j = 0; j < leftoverColumnAlignments.Length; j++)
                {
                    var grid = new GridTester(potentialSize, rowIndexes, columnIndexes, leftoverRowAlignments[i], leftoverColumnAlignments[j]);
                    grids.Add(grid);
                    grid.Test();

                    leftoverRowAlignments = leftoverRowAlignments.Except(grid.gridRowIndexes.Except([leftoverRowAlignments[i]])).ToArray();
                    leftoverColumnAlignments = leftoverColumnAlignments.Except(grid.gridColumnIndexes.Except([leftoverColumnAlignments[j]])).ToArray();
                }
            }
        }
    }

    public void Test()
    {

    }
}
