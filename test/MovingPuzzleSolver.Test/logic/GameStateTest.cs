using MovingPuzzleSolver.logic;

namespace MovingPuzzleSolver.test.logic;

using NUnit.Framework;

[TestFixture]
public class GameStateTest
{
    private GameState.Cell _cellNorthEmpty;
    private GameState.Cell _cellNorthMyCarEnd;
    private GameState.Cell _cellNorthOtherCarEnd;
    private GameState.Cell _cellNorthOtherCarMiddle;
    private GameState.Cell _cellEastEmpty;
    private GameState.Cell _cellEastMyCarEnd;
    private GameState.Cell _cellEastOtherCarEnd;
    private GameState.Cell _cellEastOtherCarMiddle;
    private GameState.Cell _cellSouthEmpty;
    private GameState.Cell _cellSouthMyCarEnd;
    private GameState.Cell _cellSouthOtherCarEnd;
    private GameState.Cell _cellSouthOtherCarMiddle;
    private GameState.Cell _cellWestEmpty;
    private GameState.Cell _cellWestMyCarEnd;
    private GameState.Cell _cellWestOtherCarEnd;
    private GameState.Cell _cellWestOtherCarMiddle;

    [SetUp]
    public void Setup()
    {
        _cellNorthEmpty = new GameState.Cell(GameState.Direction.North, GameState.Value.Empty);
        _cellNorthMyCarEnd = new GameState.Cell(GameState.Direction.North, GameState.Value.MyCarEnd);
        _cellNorthOtherCarEnd = new GameState.Cell(GameState.Direction.North, GameState.Value.OtherCarEnd);
        _cellNorthOtherCarMiddle = new GameState.Cell(GameState.Direction.North, GameState.Value.OtherCarMiddle);
        _cellEastEmpty = new GameState.Cell(GameState.Direction.East, GameState.Value.Empty);
        _cellEastMyCarEnd = new GameState.Cell(GameState.Direction.East, GameState.Value.MyCarEnd);
        _cellEastOtherCarEnd = new GameState.Cell(GameState.Direction.East, GameState.Value.OtherCarEnd);
        _cellEastOtherCarMiddle = new GameState.Cell(GameState.Direction.East, GameState.Value.OtherCarMiddle);
        _cellSouthEmpty = new GameState.Cell(GameState.Direction.South, GameState.Value.Empty);
        _cellSouthMyCarEnd = new GameState.Cell(GameState.Direction.South, GameState.Value.MyCarEnd);
        _cellSouthOtherCarEnd = new GameState.Cell(GameState.Direction.South, GameState.Value.OtherCarEnd);
        _cellSouthOtherCarMiddle = new GameState.Cell(GameState.Direction.South, GameState.Value.OtherCarMiddle);
        _cellWestEmpty = new GameState.Cell(GameState.Direction.West, GameState.Value.Empty);
        _cellWestMyCarEnd = new GameState.Cell(GameState.Direction.West, GameState.Value.MyCarEnd);
        _cellWestOtherCarEnd = new GameState.Cell(GameState.Direction.West, GameState.Value.OtherCarEnd);
        _cellWestOtherCarMiddle = new GameState.Cell(GameState.Direction.West, GameState.Value.OtherCarMiddle);
    }

    /// <summary>
    /// Ensures that every possible combination of direction and value in a <see cref="GameState.Cell"/>
    /// is correctly serialized to its expected 4-bit representation.
    /// </summary>
    /// <remarks>
    /// This test evaluates all permutations of direction (North, East, South, West) and cell value
    /// (Empty, RushMyCarEnd, OtherCarEnd, OtherCarMiddle). Each combination is verified to produce
    /// the correct nibble value using the <see cref="GameState.Cell.ToNibble"/> method.
    /// The test confirms:
    /// - North: 0b0000, 0b0100, 0b1000, 0b1100
    /// - East:  0b0001, 0b0101, 0b1001, 0b1101
    /// - South: 0b0010, 0b0110, 0b1010, 0b1110
    /// - West:  0b0011, 0b0111, 0b1011, 0b1111
    /// Validating these combinations ensures the integrity and completeness of the serialization process.
    /// </remarks>
    [Test]
    public void CellSerialization_AllValuesToNibble()
    {
        Assert.That(_cellNorthEmpty.ToNibble(), Is.EqualTo(0b0000));
        Assert.That(_cellNorthMyCarEnd.ToNibble(), Is.EqualTo(0b0100));
        Assert.That(_cellNorthOtherCarEnd.ToNibble(), Is.EqualTo(0b1000));
        Assert.That(_cellNorthOtherCarMiddle.ToNibble(), Is.EqualTo(0b1100));

        Assert.That(_cellEastEmpty.ToNibble(), Is.EqualTo(0b0001));
        Assert.That(_cellEastMyCarEnd.ToNibble(), Is.EqualTo(0b0101));
        Assert.That(_cellEastOtherCarEnd.ToNibble(), Is.EqualTo(0b1001));
        Assert.That(_cellEastOtherCarMiddle.ToNibble(), Is.EqualTo(0b1101));

        Assert.That(_cellSouthEmpty.ToNibble(), Is.EqualTo(0b0010));
        Assert.That(_cellSouthMyCarEnd.ToNibble(), Is.EqualTo(0b0110));
        Assert.That(_cellSouthOtherCarEnd.ToNibble(), Is.EqualTo(0b1010));
        Assert.That(_cellSouthOtherCarMiddle.ToNibble(), Is.EqualTo(0b1110));

        Assert.That(_cellWestEmpty.ToNibble(), Is.EqualTo(0b0011));
        Assert.That(_cellWestMyCarEnd.ToNibble(), Is.EqualTo(0b0111));
        Assert.That(_cellWestOtherCarEnd.ToNibble(), Is.EqualTo(0b1011));
        Assert.That(_cellWestOtherCarMiddle.ToNibble(), Is.EqualTo(0b1111));
    }

    /// <summary>
    /// Validates that the direction values of the <see cref="GameState.Cell"/> objects
    /// are correctly serialized to their expected 2-bit representations.
    /// </summary>
    /// <remarks>
    /// This test ensures that the direction values assigned to the cells
    /// are mapped to their respective byte values as follows:
    /// - North: 0b00
    /// - East:  0b01
    /// - South: 0b10
    /// - West:  0b11
    /// Each direction is verified for empty cells, end cells of the player's car ("RushMyCar"),
    /// and other car end and middle cells to ensure consistency in serialization across scenarios.
    /// </remarks>
    [Test]
    public void CellSerialization_VerifyDirectionBinary()
    {
        Assert.That((byte)_cellNorthEmpty.Direction, Is.EqualTo(0b00));
        Assert.That((byte)_cellNorthMyCarEnd.Direction, Is.EqualTo(0b00));
        Assert.That((byte)_cellNorthOtherCarEnd.Direction, Is.EqualTo(0b00));
        Assert.That((byte)_cellNorthOtherCarMiddle.Direction, Is.EqualTo(0b00));

        Assert.That((byte)_cellEastEmpty.Direction, Is.EqualTo(0b01));
        Assert.That((byte)_cellEastMyCarEnd.Direction, Is.EqualTo(0b01));
        Assert.That((byte)_cellEastOtherCarEnd.Direction, Is.EqualTo(0b01));
        Assert.That((byte)_cellEastOtherCarMiddle.Direction, Is.EqualTo(0b01));

        Assert.That((byte)_cellSouthEmpty.Direction, Is.EqualTo(0b10));
        Assert.That((byte)_cellSouthMyCarEnd.Direction, Is.EqualTo(0b10));
        Assert.That((byte)_cellSouthOtherCarEnd.Direction, Is.EqualTo(0b10));
        Assert.That((byte)_cellSouthOtherCarMiddle.Direction, Is.EqualTo(0b10));

        Assert.That((byte)_cellWestEmpty.Direction, Is.EqualTo(0b11));
        Assert.That((byte)_cellWestMyCarEnd.Direction, Is.EqualTo(0b11));
        Assert.That((byte)_cellWestOtherCarEnd.Direction, Is.EqualTo(0b11));
        Assert.That((byte)_cellWestOtherCarMiddle.Direction, Is.EqualTo(0b11));
    }

    /// <summary>
    /// Verifies that the binary representation of the cell's value is consistent with expected mappings
    /// across all directions and cell values in a <see cref="GameState.Cell"/>.
    /// </summary>
    /// <remarks>
    /// This test ensures the integrity of the binary encoding for cell values, validating the following relationships:
    /// - <see cref="GameState.Cell.Value.Empty"/> is represented as 0b00.
    /// - <see cref="GameState.Cell.Value.RushMyCarEnd"/> is represented as 0b01.
    /// - <see cref="GameState.Cell.Value.OtherCarEnd"/> is represented as 0b10.
    /// - <see cref="GameState.Cell.Value.OtherCarMiddle"/> is represented as 0b11.
    /// The validation is conducted for each direction (North, East, South, West) to confirm that the binary encoding
    /// for values is independent of direction. This ensures that the cell values maintain their expected
    /// binary consistency in all scenarios.
    /// </remarks>
    [Test]
    public void CellSerialization_VerifyValueBinary()
    {
        Assert.That((byte)_cellNorthEmpty.Value, Is.EqualTo(0b00));
        Assert.That((byte)_cellEastEmpty.Value, Is.EqualTo(0b00));
        Assert.That((byte)_cellSouthEmpty.Value, Is.EqualTo(0b00));
        Assert.That((byte)_cellWestEmpty.Value, Is.EqualTo(0b00));
        
        Assert.That((byte)_cellNorthMyCarEnd.Value, Is.EqualTo(0b01));
        Assert.That((byte)_cellEastMyCarEnd.Value, Is.EqualTo(0b01));
        Assert.That((byte)_cellSouthMyCarEnd.Value, Is.EqualTo(0b01));
        Assert.That((byte)_cellWestMyCarEnd.Value, Is.EqualTo(0b01));
        
        Assert.That((byte)_cellNorthOtherCarEnd.Value, Is.EqualTo(0b10));
        Assert.That((byte)_cellEastOtherCarEnd.Value, Is.EqualTo(0b10));
        Assert.That((byte)_cellSouthOtherCarEnd.Value, Is.EqualTo(0b10));
        Assert.That((byte)_cellWestOtherCarEnd.Value, Is.EqualTo(0b10));
        
        Assert.That((byte)_cellNorthOtherCarMiddle.Value, Is.EqualTo(0b11));
        Assert.That((byte)_cellEastOtherCarMiddle.Value, Is.EqualTo(0b11));
        Assert.That((byte)_cellSouthOtherCarMiddle.Value, Is.EqualTo(0b11));
        Assert.That((byte)_cellWestOtherCarMiddle.Value, Is.EqualTo(0b11));
    }
}