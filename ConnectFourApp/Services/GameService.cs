using ConnectFourApp.Models;

namespace ConnectFourApp.Services;

public class GameService
{
    private const int ColumnCount = 7;
    private const int RowCount = 6;

    public GameService()
    {
        InitializeBoard();
    }

    public Cell[,] Board { get; private set; } = new Cell[ColumnCount, RowCount];
    public Player CurrentPlayer { get; private set; } = Player.Red;
    public Player Winner { get; private set; } = Player.None;
    public GameStatus Status { get; private set; } = GameStatus.InProgress;
    public List<(int Col, int Row)> WinningCells { get; private set; } = [];
    public int RedWins { get; private set; }
    public int YellowWins { get; private set; }
    public int Draws { get; private set; }
    public int Columns => ColumnCount;
    public int Rows => RowCount;
    public bool IsGameOver => Status != GameStatus.InProgress;

    public void InitializeBoard()
    {
        Board = new Cell[ColumnCount, RowCount];

        for (var column = 0; column < ColumnCount; column++)
        {
            for (var row = 0; row < RowCount; row++)
            {
                Board[column, row] = new Cell();
            }
        }

        CurrentPlayer = Player.Red;
        Winner = Player.None;
        Status = GameStatus.InProgress;
        WinningCells = [];
    }

    public bool DropPiece(int column)
    {
        if (Status != GameStatus.InProgress || column < 0 || column >= ColumnCount)
        {
            return false;
        }

        var row = GetLowestAvailableRow(column);
        if (row < 0)
        {
            return false;
        }

        Board[column, row].Player = CurrentPlayer;

        var winningLine = CheckWinner(column, row);
        if (winningLine.Count >= 4)
        {
            Winner = CurrentPlayer;
            Status = GameStatus.Won;
            WinningCells = winningLine;
            RecordWin(Winner);
            return true;
        }

        if (IsBoardFull())
        {
            Status = GameStatus.Draw;
            WinningCells = [];
            Draws++;
            return true;
        }

        SwitchPlayer();
        return true;
    }

    public bool CanDropInColumn(int column)
    {
        return Status == GameStatus.InProgress && column >= 0 && column < ColumnCount && !IsColumnFull(column);
    }

    public void RestartGame()
    {
        InitializeBoard();
    }

    private int GetLowestAvailableRow(int column)
    {
        for (var row = RowCount - 1; row >= 0; row--)
        {
            if (Board[column, row].Player == Player.None)
            {
                return row;
            }
        }

        return -1;
    }

    private bool IsColumnFull(int column)
    {
        return GetLowestAvailableRow(column) < 0;
    }

    private bool IsBoardFull()
    {
        for (var column = 0; column < ColumnCount; column++)
        {
            if (!IsColumnFull(column))
            {
                return false;
            }
        }

        return true;
    }

    private void SwitchPlayer()
    {
        CurrentPlayer = CurrentPlayer == Player.Red ? Player.Yellow : Player.Red;
    }

    private void RecordWin(Player winner)
    {
        if (winner == Player.Red)
        {
            RedWins++;
        }
        else if (winner == Player.Yellow)
        {
            YellowWins++;
        }
    }

    private List<(int Col, int Row)> CheckWinner(int column, int row)
    {
        var horizontal = CheckHorizontal(column, row);
        if (horizontal.Count >= 4)
        {
            return horizontal;
        }

        var vertical = CheckVertical(column, row);
        if (vertical.Count >= 4)
        {
            return vertical;
        }

        var diagonal = CheckDiagonal(column, row);
        if (diagonal.Count >= 4)
        {
            return diagonal;
        }

        return [];
    }

    private List<(int Col, int Row)> CheckHorizontal(int column, int row)
    {
        return FindWinningLine(column, row, 1, 0);
    }

    private List<(int Col, int Row)> CheckVertical(int column, int row)
    {
        return FindWinningLine(column, row, 0, 1);
    }

    private List<(int Col, int Row)> CheckDiagonal(int column, int row)
    {
        var ascending = FindWinningLine(column, row, 1, 1);
        if (ascending.Count >= 4)
        {
            return ascending;
        }

        return FindWinningLine(column, row, 1, -1);
    }

    private List<(int Col, int Row)> FindWinningLine(int column, int row, int deltaColumn, int deltaRow)
    {
        var line = new List<(int Col, int Row)>();

        for (var step = 1; step <= 3; step++)
        {
            var targetColumn = column - (deltaColumn * step);
            var targetRow = row - (deltaRow * step);

            if (!IsWithinBounds(targetColumn, targetRow) || Board[targetColumn, targetRow].Player != CurrentPlayer)
            {
                break;
            }

            line.Add((targetColumn, targetRow));
        }

        line.Reverse();
        line.Add((column, row));

        for (var step = 1; step <= 3; step++)
        {
            var targetColumn = column + (deltaColumn * step);
            var targetRow = row + (deltaRow * step);

            if (!IsWithinBounds(targetColumn, targetRow) || Board[targetColumn, targetRow].Player != CurrentPlayer)
            {
                break;
            }

            line.Add((targetColumn, targetRow));
        }

        return line.Count >= 4 ? line.Take(4).ToList() : [];
    }

    private bool IsWithinBounds(int column, int row)
    {
        return column >= 0 && column < ColumnCount && row >= 0 && row < RowCount;
    }
}

public enum GameStatus
{
    InProgress,
    Won,
    Draw
}
