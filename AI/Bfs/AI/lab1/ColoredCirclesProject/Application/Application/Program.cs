// See https://aka.ms/new-console-template for more information
using Source;

namespace Program
{
    using Application;
 
    
    using Source.Commons;
    using System.Text.Json;

    public static class Game
    {
        private const string d2Path = "C:\\Users\\denis\\source\\repos\\newLabs\\AI\\Bfs\\AI\\lab1\\ColoredCirclesProject\\Tests\\TestData\\tests_d2.json";
        private const string d7Path = "C:\\Users\\denis\\source\\repos\\newLabs\\AI\\Bfs\\AI\\lab1\\ColoredCirclesProject\\Tests\\TestData\\tests_d7.json";
        private const string d10Path = "C:\\Users\\denis\\source\\repos\\newLabs\\AI\\Bfs\\AI\\lab1\\ColoredCirclesProject\\Tests\\TestData\\tests_d10.json";
        private const string d11Path = "C:\\Users\\denis\\source\\repos\\newLabs\\AI\\Bfs\\AI\\lab1\\ColoredCirclesProject\\Tests\\TestData\\tests_d11.json";
        private const string d12Path = "C:\\Users\\denis\\source\\repos\\newLabs\\AI\\Bfs\\AI\\lab1\\ColoredCirclesProject\\Tests\\TestData\\tests_d12.json";
        public static void Main()
        {
            //var d2SetContent = File.ReadAllText(d2Path);
            //var d7SetContent = File.ReadAllText(d7Path);
            //var d10SetContent = File.ReadAllText(d10Path);
            //var d11SetContent = File.ReadAllText(d11Path);
            //var d12SetContent = File.ReadAllText(d12Path);

            //var d2Set = JsonSerializer.Deserialize<TestSet>(d2SetContent);
            //var d7Set = JsonSerializer.Deserialize<TestSet>(d7SetContent);
            //var d10Set = JsonSerializer.Deserialize<TestSet>(d10SetContent);
            //var d11Set = JsonSerializer.Deserialize<TestSet>(d11SetContent);
            //var d12Set = JsonSerializer.Deserialize<TestSet>(d12SetContent);

            //var data = DataLoader.LoadData();

            //for (int i = 0; i < d2Set.Set.Length; i++)
            //{

            //    var currentInput = d2Set.Set[i];

            //    var gameContext = new GameContext(data.Geometry, d2Set.Set[i]);

            //    var bfs = new Bfs(gameContext);

            //    var idfs = new IDFS(gameContext);

            //    var heuristic_1 = new DfsWithHeuristic(gameContext, useSecondHeurist: false);

            //    var heuristic_2 = new DfsWithHeuristic(gameContext, useSecondHeurist: true);
            //    bfs.FindWay(new TestInfo { D = 2, Algorithm = SearchAlgorithm.BFS });
            //    idfs.FindWay(new TestInfo { D = 2, Algorithm = SearchAlgorithm.IDFS });
            //    heuristic_1.FindWay(new TestInfo { D = 2, Algorithm = SearchAlgorithm.HEURISTIC_1 });
            //    heuristic_2.FindWay(new TestInfo { D = 2, Algorithm = SearchAlgorithm.HEURISTIC_2 });

            //}
            //for (int i = 0; i < d7Set.Set.Length; i++)
            //{

            //    var currentInput = d7Set.Set[i];

            //    var gameContext = new GameContext(data.Geometry, d7Set.Set[i]);



            //    var bfs = new Bfs(gameContext);

            //    var idfs = new IDFS(gameContext);

            //    var heuristic_1 = new DfsWithHeuristic(gameContext, useSecondHeurist: false);

            //    var heuristic_2 = new DfsWithHeuristic(gameContext, useSecondHeurist: true);
            //    bfs.FindWay(new TestInfo { D = 7, Algorithm = SearchAlgorithm.BFS });
            //    idfs.FindWay(new TestInfo { D = 7, Algorithm = SearchAlgorithm.IDFS });
            //    heuristic_1.FindWay(new TestInfo { D = 7, Algorithm = SearchAlgorithm.HEURISTIC_1 });
            //    heuristic_2.FindWay(new TestInfo { D = 7, Algorithm = SearchAlgorithm.HEURISTIC_2 });
            //}
            //for (int i = 0; i < d10Set.Set.Length; i++)
            //{

            //    var currentInput = d10Set.Set[i];

            //    var gameContext = new GameContext(data.Geometry, d10Set.Set[i]);


            //    var bfs = new Bfs(gameContext);

            //    var idfs = new IDFS(gameContext);

            //    var heuristic_1 = new DfsWithHeuristic(gameContext, useSecondHeurist: false);

            //    var heuristic_2 = new DfsWithHeuristic(gameContext, useSecondHeurist: true);
            //    bfs.FindWay(new TestInfo { D = 10, Algorithm = SearchAlgorithm.BFS });
            //    idfs.FindWay(new TestInfo { D = 10, Algorithm = SearchAlgorithm.IDFS });
            //    heuristic_1.FindWay(new TestInfo { D = 10, Algorithm = SearchAlgorithm.HEURISTIC_1 });
            //    heuristic_2.FindWay(new TestInfo { D = 10, Algorithm = SearchAlgorithm.HEURISTIC_2 });
            //}
            //for (int i = 0; i < d11Set.Set.Length; i++)
            //{

            //    var currentInput = d11Set.Set[i];

            //    var gameContext = new GameContext(data.Geometry, d11Set.Set[i]);



            //    var bfs = new Bfs(gameContext);

            //    var idfs = new IDFS(gameContext);

            //    var heuristic_1 = new DfsWithHeuristic(gameContext, useSecondHeurist: false);

            //    var heuristic_2 = new DfsWithHeuristic(gameContext, useSecondHeurist: true);

            //    bfs.FindWay(new TestInfo { D = 11, Algorithm = SearchAlgorithm.BFS });
            //    idfs.FindWay(new TestInfo { D = 11, Algorithm = SearchAlgorithm.IDFS });
            //    heuristic_1.FindWay(new TestInfo { D = 11, Algorithm = SearchAlgorithm.HEURISTIC_1 });
            //    heuristic_2.FindWay(new TestInfo { D = 11, Algorithm = SearchAlgorithm.HEURISTIC_2 });
            //}
            //for (int i = 0; i < d12Set.Set.Length; i++)
            //{

            //    var currentInput = d12Set.Set[i];

            //    var gameContext = new GameContext(data.Geometry, d12Set.Set[i]);



            //    var bfs = new Bfs(gameContext);

            //    var idfs = new IDFS(gameContext);

            //    var heuristic_1 = new DfsWithHeuristic(gameContext, useSecondHeurist: false);

            //    var heuristic_2 = new DfsWithHeuristic(gameContext, useSecondHeurist: true);
            //    bfs.FindWay(new TestInfo { D = 12, Algorithm = SearchAlgorithm.BFS });
            //    idfs.FindWay(new TestInfo { D = 12, Algorithm = SearchAlgorithm.IDFS });
            //    heuristic_1.FindWay(new TestInfo { D = 12, Algorithm = SearchAlgorithm.HEURISTIC_1 });
            //    heuristic_2.FindWay(new TestInfo { D = 12, Algorithm = SearchAlgorithm.HEURISTIC_2 });
            //}

            
            var pathToLoad = Path.Combine(Directory.GetCurrentDirectory(), "bStar", "bStarConfig.json");
            var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), "bStar", "bStarResult.json");
            var indexData = 0;

            var intitalConfigContent = File.ReadAllText(pathToLoad);

            var config = JsonSerializer.Deserialize<BstarConfig>(intitalConfigContent);

            
            foreach(var data in config!.DataArray)
            {
                var len = data.BStar.Length;

                double[] results = new double[len];

                for(int i = 0; i < len; i++)
                {
                    results[i] = Calculate((int)data.BStar[i], data.D);
                }
            }
             

            
        }

        private static double Calculate(int n, int d, double epsilon = 1e-10)
        {
            double left = 0;

            double right = Math.Max(1, n);

            double target = n + 1.0;

            while (right - left > epsilon)
            {
                double middle = (left + right) / 2;

                if(Sum(middle, d) < target)
                {
                    left = middle;
                }
                else
                {
                    right = middle; 
                }
       
            }
            return (left + right) / 2;
        }
        private static double Sum(double b, int depth)
        {
            double result = 1;
            double pow = 1;

            for (int i = 1; i <= depth; i++)
            {
                pow *= b;
                result += pow;
            }

            return result;
        }
    }
}
