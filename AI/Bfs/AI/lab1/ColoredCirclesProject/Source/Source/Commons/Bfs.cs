using System.Drawing;
using System.Reflection.Metadata;
using Source.Analyse;
using Source.Commons;
using Source.Model;

namespace Source.Commons
{
   
    public class Bfs : SearchBase
    {
        private bool isFoundTheWay = false;
        private readonly GameContext _context;

        private  SearchStatistics _statistic { get; set; } = new();      
        private Queue<(State currState, List<(string, int)> move)> _possibleWays { get; set; } = new();

        private HashSet<string> _visited = new();

        private HashSet<string> _closed = new();

        public Bfs(GameContext context)
        {

            _context = context;

            Validate(context);

            _visited.Add(ColorToString(context.InputData.StartState));

            _possibleWays.Enqueue((context.InputData.StartState, new()));

        }
        private string ColorToString(State state)
        {
            var colors = new List<string>();

            for (int i = 0; i < state.Balls.Length; i++)
            {
                var ballColor = state.Balls[i].Color.ToString();
                colors.Add(ballColor);
            }

            return string.Join("-", colors);
        }
       public static void Validate(GameContext ctx)
{
    int n = ctx.InputData.StartState.Balls.Length;

    if (ctx.InputData.TargetState.Balls.Length != n)
        throw new InvalidOperationException(
            $"В Start {n} шариков, а в Target {ctx.InputData.TargetState.Balls.Length}");

    var used = ctx.Geometry.Rings.SelectMany(r => r.Positions).ToHashSet();

    foreach (int p in used)
        if (p < 0 || p >= n)
            throw new InvalidOperationException(
                $"Позиция {p} есть в кольцах, но шариков всего {n}");

    for (int i = 0; i < n; i++)
        if (!used.Contains(i))
            throw new InvalidOperationException($"Позиция {i} не входит ни в одно кольцо");

    var a = ctx.InputData.StartState.Balls.Select(b => b.Color).OrderBy(c => c);
    var b2 = ctx.InputData.TargetState.Balls.Select(b => b.Color).OrderBy(c => c);

            if (!a.SequenceEqual(b2))
                throw new InvalidOperationException("Набор цветов в Start и Target не совпадает");
        }
        public List<(string ringName, int direction)> GetPossibleActions()
        {
            var actions = new List<(string, int)>();

            foreach (var ring in _context.Geometry.Rings)
            {
                actions.Add((ring.Name, -1));
                actions.Add((ring.Name, 1));
            }
            return actions;
        }
        public bool IsVisited(State state)
        {
            return _visited.Contains(ColorToString(state));
        }
        public List<(string ringName, int direction)> FindWay(TestInfo currentTest = default)
        {

            while (_possibleWays.Count > 0)
            {
                _statistic.Iterations++;

                var way = _possibleWays.Dequeue();

                string currentKey = ColorToString(way.currState);

                _closed.Add(currentKey);

                if (IsTarget(way.currState))
                {
                    UpdateMaxNodes();
                    _statistic.TestInformation = currentTest;
                    _statistic.N = _visited.Count - 1;
                    AnaliticSaver.SaveAnalitic(_statistic);
                    return way.move;
                }

                List<(string ringName, int direction)> possibleActions = GetPossibleActions();

                foreach (var action in possibleActions)
                {
                    var stateAfterRotate = Rotate(way.currState, action.ringName, action.direction);

                    if (!IsVisited(stateAfterRotate))
                    {
                        var colorsAfterRotate = ColorToString(stateAfterRotate);

                        _visited.Add(colorsAfterRotate);

                        var newMove = new List<(string, int)>(way.move)
                        {
                            (action.ringName, action.direction)
                        };

                        _possibleWays.Enqueue((stateAfterRotate, newMove));
                    }
                }

                UpdateMaxNodes();

            }

            return [];
        }
        private void UpdateMaxNodes()
        {
            var M = _possibleWays.Count + _closed.Count;

            if(M > _statistic.MaxNodesInMemory)
            {
                _statistic.MaxNodesInMemory = M;
            }
        }
        public State Rotate(State current, string ringName, int direction)
        {
            int[] order = _context.Geometry.Rings
            .FirstOrDefault(r => r.Name == ringName)!
            .Positions;

            int k = order.Length;

            ColoredBall[] newBallsPosition = (ColoredBall[])current.Balls.Clone();

            var oldColors = new AppColors[k];

            for (int i = 0; i < k; i++)
            {
                var currentColor = current.Balls[order[i]].Color;

                oldColors[i] = currentColor;
            }

            for (int i = 0; i < k; i++)
            {
                var a = i - direction;

                int sourceIndex = Mod(a, k);

                newBallsPosition[order[i]] = new ColoredBall
                {
                    Color = oldColors[sourceIndex]
                };
            }
            return new State
            {
                Balls = newBallsPosition
            };
        }
        private  int Mod(int a, int m) => ((a % m) + m) % m;
        private bool IsTarget(State state)
        {
            if (ColorToString(state) == ColorToString(_context.InputData.TargetState))
            {
                isFoundTheWay = true;
                return true;
            }
            return false;
        }
        private (char symbol, ConsoleColor color) GetColorSymbol(AppColors color)
{
    return color switch
    {
        AppColors.Purple => ('P', ConsoleColor.Magenta),
        AppColors.Cyan => ('C', ConsoleColor.Cyan),
        AppColors.Red => ('R', ConsoleColor.Red),
        AppColors.Green => ('G', ConsoleColor.Green),
        AppColors.Blue => ('B', ConsoleColor.Blue),
        AppColors.Yellow => ('Y', ConsoleColor.Yellow),
        AppColors.White => ('W', ConsoleColor.White),
        _ => throw new NotSupportedException($"Не известный цвет {color}")
    };
}
        public void PrintState(State state)
        {
            Console.WriteLine();
            Console.WriteLine("       0 1 2 3 4 5 6 7 8 9 10 11");

            foreach (var ring in _context.Geometry.Rings)
            {
                Console.Write($"{ring.Name,-7}");

                for (int position = 0; position < state.Balls.Length; position++)
                {
                    if (ring.Positions.Contains(position))
                    {
                        (char symbol, ConsoleColor color) = GetColorSymbol(state.Balls[position].Color);
                        Console.ForegroundColor = color;
                        Console.Write($" {symbol}");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else
                    {
                        Console.Write("· ");
                    }
                }

                Console.WriteLine();
            }


            Console.WriteLine();
        }
public void PrintSolution(List<(string ringName, int direction)> solution)
{
    var currentState = _context.InputData.StartState;

    Console.WriteLine("========== Начало ==========");
    PrintState(currentState);

    for (int i = 0; i < solution.Count; i++)
    {
        var move = solution[i];

        currentState = Rotate(
            currentState,
            move.ringName,
            move.direction);

        Console.WriteLine(
            $"========== Шаг {i + 1}: " +
            $"{move.ringName} " +
            $"{(move.direction == 1 ? "Вправо" : "Влево")} ==========");

        PrintState(currentState);
    }

    Console.WriteLine("========== Цель ==========");
    PrintState(currentState);
}
    }
}  
  
  
  
