using System;

namespace RingwormSimulation
{
    public class SimulationEngine
    {
        public int Size { get; private set; }
        public Cell[,] Grid { get; private set; }
        private double _prob;
        private int _duration;
        private Random _random = new Random();

        // Ось цей конструктор, якого не вистачало:
        public SimulationEngine(int size, double prob, int duration)
        {
            // Робимо розмір непарним, як того вимагає завдання
            Size = size % 2 == 0 ? size + 1 : size;
            _prob = prob;
            _duration = duration;
            Grid = new Cell[Size, Size];

            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    Grid[i, j] = new Cell(i, j);

            // Початкове зараження чітко в центрі
            int center = Size / 2;
            Grid[center, center].State = CellState.Infected;
            Grid[center, center].TimeInState = 0;
        }

        public void Step()
        {
            // Створюємо тимчасовий масив для нових станів (щоб зміни не заважали одна одній)
            var nextStates = new (CellState state, int time)[Size, Size];

            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    var cell = Grid[i, j];
                    var nextState = cell.State;
                    var nextTime = cell.TimeInState + 1;

                    if (cell.State == CellState.Infected)
                    {
                        if (nextTime >= _duration)
                        {
                            nextState = CellState.Immune;
                            nextTime = 0;
                        }
                    }
                    else if (cell.State == CellState.Immune)
                    {
                        if (nextTime >= 4) // Час імунітету
                        {
                            nextState = CellState.Healthy;
                            nextTime = 0;
                        }
                    }
                    else if (cell.State == CellState.Healthy)
                    {
                        if (HasInfectedNeighbor(i, j))
                        {
                            nextState = CellState.Infected;
                            nextTime = 0;
                        }
                        else
                        {
                            nextTime = 0;
                        }
                    }

                    nextStates[i, j] = (nextState, nextTime);
                }
            }

            // Переносимо результати в основну сітку
            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                {
                    Grid[i, j].State = nextStates[i, j].state;
                    Grid[i, j].TimeInState = nextStates[i, j].time;
                }
        }

        private bool HasInfectedNeighbor(int x, int y)
        {
            int[] dX = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] dY = { -1, 0, 1, -1, 1, -1, 0, 1 };

            for (int i = 0; i < 8; i++)
            {
                int nx = x + dX[i];
                int ny = y + dY[i];

                if (nx >= 0 && nx < Size && ny >= 0 && ny < Size)
                {
                    if (Grid[nx, ny].State == CellState.Infected)
                    {
                        // Використовуємо імовірність p з інтерфейсу
                        if (_random.NextDouble() <= _prob) return true;
                    }
                }
            }
            return false;
        }
    }
}