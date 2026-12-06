using System;
using System.Collections.Generic;

namespace Tetris
{
    public class GameEngine
    {
        public const int BoardWidth = 10;
        public const int BoardHeight = 20;
        private int moveCount = 0;
        private const int MaxMoves = 15; 
        public int[,] Board { get; private set; }
        public int CurrentType { get; private set; }
        public int CurrentRotation { get; private set; }
        public int CurrentX { get; private set; }
        public int CurrentY { get; private set; }
        public int NextType { get; private set; }
        public int NextRotation { get; private set; }
        public int Score { get; private set; }
        public int Level { get; private set; }
        public int LinesCleared { get; private set; }
        public bool IsGameOver { get; private set; }
        private Random rng = new Random();
        private static readonly int[][][,] Shapes = BuildShapes();
        private static readonly int[] LineScores = { 0, 100, 300, 500, 800 };

        public GameEngine()
        {
            Reset();
        }
        public void Reset()
        {
            Board = new int[BoardHeight, BoardWidth];
            Score = 0;
            Level = 1;
            LinesCleared = 0;
            IsGameOver = false;
            NextType = rng.Next(0, 7);
            NextRotation = 0;
            SpawnPiece();
        }
        public void SpawnPiece()
        {
            moveCount = 0;
            CurrentType = NextType;
            CurrentRotation = NextRotation;
            CurrentX = 3;
            CurrentY = 0;
            NextType = rng.Next(0, 7);
            NextRotation = 0;
            if (!IsValidPosition(CurrentType, CurrentRotation, CurrentX, CurrentY))
            {
                IsGameOver = true;
            }
        }
        public bool IsGrounded()
        {
            return !IsValidPosition(CurrentType, CurrentRotation, CurrentX, CurrentY + 1);
        }
        public bool TryMove(int dx, int dy)
        {
            if (IsValidPosition(CurrentType, CurrentRotation, CurrentX + dx, CurrentY + dy))
            {
                if (dy == 0 && IsGrounded())
                {
                    moveCount++; 
                    if (moveCount >= MaxMoves)
                    {
                        LockPiece();
                        return false; 
                    }
                }
                CurrentX += dx;
                CurrentY += dy;
                return true;
            }
            return false;
        }
        public void Rotate()
        {
            if (IsGrounded())
            {
                moveCount++;
                if (moveCount >= MaxMoves)
                {
                    LockPiece();
                    return;
                }
            }
            int newRotation = (CurrentRotation + 1) % 4;
            if (IsValidPosition(CurrentType, newRotation, CurrentX, CurrentY))
            {
                CurrentRotation = newRotation;
            }
            else
            {
                for (int dx = -1; dx <= 1; dx += 2)
                {
                    if (IsValidPosition(CurrentType, newRotation, CurrentX + dx, CurrentY))
                    {
                        CurrentRotation = newRotation;
                        CurrentX += dx;
                        break;
                    }
                }
            }
        }
        public void HardDrop()
        {
            while (TryMove(0, 1)) { }
            LockPiece();
        }
        public void Tick()
        {
            if (!TryMove(0, 1))
            {
                LockPiece();
            }
        }
        private void LockPiece()
        {
            foreach (var (x, y) in GetCells(CurrentType, CurrentRotation, CurrentX, CurrentY))
            {
                if (y >= 0 && y < BoardHeight && x >= 0 && x < BoardWidth)
                    Board[y, x] = CurrentType + 1;
            }
            ClearLines();
            if (!IsGameOver)
                SpawnPiece();
        }
        private void ClearLines()
        {
            int cleared = 0;
            for (int y = BoardHeight - 1; y >= 0; y--)
            {
                bool full = true;
                for (int x = 0; x < BoardWidth; x++)
                {
                    if (Board[y, x] == 0) { full = false; break; }
                }
                if (full)
                {
                    for (int yy = y; yy > 0; yy--)
                        for (int x = 0; x < BoardWidth; x++)
                            Board[yy, x] = Board[yy - 1, x];
                    for (int x = 0; x < BoardWidth; x++)
                        Board[0, x] = 0;
                    cleared++;
                    y++;
                }
            }
            if (cleared > 0)
            {
                Score += LineScores[cleared] * Level;
                LinesCleared += cleared;
                Level = LinesCleared / 10 + 1;
            }
        }
        public bool IsValidPosition(int type, int rotation, int px, int py)
        {
            foreach (var (x, y) in GetCells(type, rotation, px, py))
            {
                if (x < 0 || x >= BoardWidth || y >= BoardHeight) return false;
                if (y < 0) continue;
                if (Board[y, x] != 0) return false;
            }
            return true;
        }
        public IEnumerable<(int x, int y)> GetCells(int type, int rotation, int px, int py)
        {
            var mask = Shapes[type][rotation];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    if (mask[r, c] == 1)
                        yield return (px + c, py + r);
        }
        private static int[][][,] BuildShapes()
        {
            var s = new int[7][][,];
            // I 
            s[0] = new int[4][,]
            {
                new int[4,4] { {0,0,0,0},{1,1,1,1},{0,0,0,0},{0,0,0,0} },
                new int[4,4] { {0,0,1,0},{0,0,1,0},{0,0,1,0},{0,0,1,0} },
                new int[4,4] { {0,0,0,0},{0,0,0,0},{1,1,1,1},{0,0,0,0} },
                new int[4,4] { {0,1,0,0},{0,1,0,0},{0,1,0,0},{0,1,0,0} },
            };
            // O 
            var o = new int[4, 4] { { 0, 1, 1, 0 }, { 0, 1, 1, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 } };
            s[1] = new int[4][,] { o, o, o, o };
            // T 
            s[2] = new int[4][,]
            {
                new int[4,4] { {0,1,0,0},{1,1,1,0},{0,0,0,0},{0,0,0,0} },
                new int[4,4] { {0,1,0,0},{0,1,1,0},{0,1,0,0},{0,0,0,0} },
                new int[4,4] { {0,0,0,0},{1,1,1,0},{0,1,0,0},{0,0,0,0} },
                new int[4,4] { {0,1,0,0},{1,1,0,0},{0,1,0,0},{0,0,0,0} },
            };
            // S 
            s[3] = new int[4][,]
            {
                new int[4,4] { {0,1,1,0},{1,1,0,0},{0,0,0,0},{0,0,0,0} },
                new int[4,4] { {0,1,0,0},{0,1,1,0},{0,0,1,0},{0,0,0,0} },
                new int[4,4] { {0,0,0,0},{0,1,1,0},{1,1,0,0},{0,0,0,0} },
                new int[4,4] { {1,0,0,0},{1,1,0,0},{0,1,0,0},{0,0,0,0} },
            };
            // Z 
            s[4] = new int[4][,]
            {
                new int[4,4] { {1,1,0,0},{0,1,1,0},{0,0,0,0},{0,0,0,0} },
                new int[4,4] { {0,0,1,0},{0,1,1,0},{0,1,0,0},{0,0,0,0} },
                new int[4,4] { {0,0,0,0},{1,1,0,0},{0,1,1,0},{0,0,0,0} },
                new int[4,4] { {0,1,0,0},{1,1,0,0},{1,0,0,0},{0,0,0,0} },
            };
            // J 
            s[5] = new int[4][,]
            {
                new int[4,4] { {1,0,0,0},{1,1,1,0},{0,0,0,0},{0,0,0,0} },
                new int[4,4] { {0,1,1,0},{0,1,0,0},{0,1,0,0},{0,0,0,0} },
                new int[4,4] { {0,0,0,0},{1,1,1,0},{0,0,1,0},{0,0,0,0} },
                new int[4,4] { {0,1,0,0},{0,1,0,0},{1,1,0,0},{0,0,0,0} },
            };
            // L 
            s[6] = new int[4][,]
            {
                new int[4,4] { {0,0,1,0},{1,1,1,0},{0,0,0,0},{0,0,0,0} },
                new int[4,4] { {0,1,0,0},{0,1,0,0},{0,1,1,0},{0,0,0,0} },
                new int[4,4] { {0,0,0,0},{1,1,1,0},{1,0,0,0},{0,0,0,0} },
                new int[4,4] { {1,1,0,0},{0,1,0,0},{0,1,0,0},{0,0,0,0} },
            };
            return s;
        }
    }
}