using System;

namespace MovingPuzzleSolver.logic;

public class GameState
{
    public enum Direction : byte { North, East, South, West } // 2 bits (0..3)
    public enum Value : byte { Empty, MyCarEnd, OtherCarEnd, OtherCarMiddle } // 2 bits (0..3)
    
    public readonly record struct Cell(Direction Direction = Direction.North, Value Value = Value.Empty)
    {
        public byte ToNibble() => (byte)(((byte)Value << 2) | (byte)Direction);

        public static Cell FromNibble(byte n) =>
            new((Direction)((n >> 2) & 0b11), (Value)(n & 0b11));
    }

    public static void Main(string[] args)
    {
        Cell cell = new Cell();
        Console.Write(cell);
    }

    public sealed class Grid
    {
        public const int Size = 6;
        public const int CellCount = Size * Size; // 36
        public const int ByteCount = CellCount / 2; // 18

        private readonly Cell[] _cells = new Cell[CellCount];

        private static int Index(int x, int y)
        {
            if ((uint)x >= Size || (uint)y >= Size)
                throw new ArgumentOutOfRangeException();
            return x * Size + y;
        }

        public Cell this[int x, int y]
        {
            get => _cells[Index(x, y)];
            set => _cells[Index(x, y)] = value;
        }
    }
}