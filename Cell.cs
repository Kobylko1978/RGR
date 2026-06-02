namespace RingwormSimulation
{
    public class Cell
    {
        public CellState State { get; set; }
        public int TimeInState { get; set; }
        public Cell(int x, int y) { State = CellState.Healthy; TimeInState = 0; }
    }
}