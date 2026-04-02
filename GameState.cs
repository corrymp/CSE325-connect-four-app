namespace ConnectFour;

public class GameState
{
    public enum WinState { No_Winner = 0, Player1_Wins = 1, Player2_Wins = 2, Tie = 3 }
    public byte COLS { get; set; } = 7;
    public byte ROWS { get; set; } = 6;
    public byte SPACES => (byte)(COLS * ROWS);
    public int PlayerTurn => TheBoard.Count(x => x != 0) % 2 + 1;
    public int CurrentTurn => TheBoard.Count(x => x != 0);
    public readonly List<int[]> WinningPlaces = [];
    public List<int> TheBoard { get; private set; } = [];
    public void ResetBoard() => TheBoard = [.. new int[SPACES]];
    public GameState() { Recalculate(); }
    public void SetBoard(byte cols, byte rows)
    {
        COLS = cols;
        ROWS = rows;
        Recalculate();
    }
    private void Recalculate()
    {
        ResetBoard();
        CalculateWinningPlaces();
    }
    public void CalculateWinningPlaces()
    {
        WinningPlaces.Clear();

        byte C2 = (byte)(COLS * 2);
        byte C3 = (byte)(COLS * 3);
        byte D1 = (byte)(COLS + 1);
        byte D2 = (byte)(D1 * 2);
        byte D3 = (byte)(D1 * 3);
        byte E1 = (byte)(COLS - 1);
        byte E2 = (byte)(C2 - 2);
        byte E3 = (byte)(C3 - 3);

        for (byte row = 0; row < ROWS; row++)
        {
            byte rowColEnd = (byte)((row + 1) * COLS - 4);
            byte checkCol = (byte)(row * COLS);
            while (checkCol <= rowColEnd && checkCol + 3 < SPACES)
            {
                WinningPlaces.Add([checkCol, checkCol + 1, checkCol + 2, checkCol + 3]);
                checkCol++;
            }
        }

        for (byte col = 0; col < COLS; col++)
        {
            byte colRowEnd = (byte)(SPACES - col);
            byte checkRow = col;
            while (checkRow <= colRowEnd && checkRow + C3 < SPACES)
            {
                WinningPlaces.Add([checkRow, checkRow + COLS, checkRow + C2, checkRow + C3]);
                checkRow += COLS;
            }
        }

        for (byte col = 0; col < COLS - 3; col++)
        {
            byte colRowEnd = (byte)(SPACES - col);
            byte checkPos = (byte)(C3 + col);
            while (checkPos <= colRowEnd && checkPos < SPACES)
            {
                WinningPlaces.Add([checkPos, checkPos - E1, checkPos - E2, checkPos - E3]);
                checkPos += COLS;
            }
        }

        for (byte col = 0; col < COLS - 3; col++)
        {
            byte colRowEnd = (byte)(SPACES - col);
            byte checkPos = col;
            while (checkPos <= colRowEnd && checkPos + C3 < SPACES)
            {
                WinningPlaces.Add([checkPos, checkPos + D1, checkPos + D2, checkPos + D3]);
                checkPos += COLS;
            }
        }
    }
    public WinState CheckForWin()
    {
        if (TheBoard.Count(x => x != 0) < 7) return WinState.No_Winner;
        foreach (var scenario in WinningPlaces)
        {
            if (TheBoard[scenario[0]] == 0) continue;
            if (TheBoard[scenario[0]] == TheBoard[scenario[1]] &&
                TheBoard[scenario[1]] == TheBoard[scenario[2]] &&
                TheBoard[scenario[2]] == TheBoard[scenario[3]]
            ) return (WinState)TheBoard[scenario[0]];
        }
        if (TheBoard.Count(x => x != 0) == SPACES) return WinState.Tie;
        return WinState.No_Winner;
    }
    public byte PlayPiece(int column)
    {
        if (CheckForWin() != 0) throw new ArgumentException("Game is over");
        if (column > COLS) throw new ArgumentException("Invalid column");
        if (TheBoard[column] != 0) throw new ArgumentException("Column is full");
        var landingSpot = column;
        for (var i = column; i < SPACES; i += COLS)
        {
            if (i >= SPACES) break;
            if (TheBoard[landingSpot + COLS] != 0) break;
            landingSpot = i;
        }
        TheBoard[landingSpot] = PlayerTurn;
        return ConvertLandingSpotToRow(landingSpot);
    }
    private byte ConvertLandingSpotToRow(int landingSpot) => (byte)(Math.Floor(landingSpot / (decimal)COLS) + 1);
}
