using System.Text.Json;
using Source.Common;
using Source.Commons;
using Source.Model;

namespace Generator
{
    public class Generator
    {
        // Использование: Generator --d 2,5,8,11,14 --count 20 --out TestData
        public static void Main(string[] args)
        {
            int[] depths = { 2, 5, 8, 11, 14 };
            int count = 20;
            string outDir = "TestData";

            for (int i = 0; i < args.Length - 1; i++)
            {
                switch (args[i])
                {
                    case "-d":
                    case "--d":
                        depths = args[i + 1].Split(',').Select(int.Parse).ToArray();
                        break;
                    case "--count":
                        count = int.Parse(args[i + 1]);
                        break;
                    case "--out":
                        outDir = args[i + 1];
                        break;
                }
            }

            Directory.CreateDirectory(outDir);

            var (geometry, input) = DataLoader.LoadData();
            if (input is null)
            {
                Console.WriteLine("INPUT IS NULL");
                return;
            }

            Console.WriteLine($"Коэффициент ветвления: {geometry.Rings.Count() * 2}");

            foreach (int d in depths)
            {
                var tests = Generate(geometry, input.TargetState, d, count);

                var path = Path.Combine(outDir, $"tests_d{d}.json");
                File.WriteAllText(path,
                    JsonSerializer.Serialize(tests, new JsonSerializerOptions { WriteIndented = true }));

                Console.WriteLine($"d={d}: сохранено {tests.Count} состояний -> {path}");
            }
        }

        private static List<UserInput> Generate(GameGeometry geometry, State target, int d, int count)
        {
            var rings = geometry.Rings.ToList();
            var found = new List<UserInput>();
            var seen = new HashSet<string>();

            // нужен только ради Rotate
            var helper = new DfsWithHeuristic(
                new GameContext(geometry, new UserInput { StartState = target, TargetState = target }), true);

            const int maxAttempts = 100_000;
            int attempts = 0;

            while (found.Count < count)
            {
                if (++attempts > maxAttempts)
                {
                    Console.WriteLine($"d={d}: за {maxAttempts} попыток найдено только {found.Count} из {count}. " +
                                      "Возможно, состояний с оптимальной длиной d меньше, чем нужно.");
                    break;
                }

                // 1. Обратный отсчёт: d случайных ходов от цели без взаимно компенсирующих
                var state = target;
                (string ring, int dir)? last = null;

                for (int i = 0; i < d; i++)
                {
                    (string ring, int dir) move;
                    do
                    {
                        move = (rings[Random.Shared.Next(rings.Count)].Name,
                                Random.Shared.Next(2) == 0 ? -1 : 1);
                    }
                    while (last is { } l && l.ring == move.ring && l.dir == -move.dir);

                    state = helper.Rotate(state, move.ring, move.dir);
                    last = move;
                }

                // 2. Без дубликатов и без самой цели
                var key = string.Join("-", state.Balls.Select(b => b.Color));
                if (!seen.Add(key)) continue;

                // 3. Проверяем, что оптимальная длина действительно равна d
                var candidate = new UserInput { StartState = state, TargetState = target };
                var context = new GameContext(geometry, candidate);
                int optimal = new DfsWithHeuristic(context, true).FindWay(default, saveStats: false).Count;

                if (optimal == d)
                {
                    found.Add(candidate);
                    Console.WriteLine($"  d={d}: {found.Count}/{count}");
                }
            }

            return found;
        }
    }
}