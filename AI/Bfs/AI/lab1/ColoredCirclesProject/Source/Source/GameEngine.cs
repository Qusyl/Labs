namespace Source
{
    using Source.Analyse;
   
    using Source.Commons;
    using Source.Model;

    public class GameEngine
    {
        public GameContext Context { get; init; }

        private Commons.DfsWithHeuristic _graph { get; init; }

        public GameEngine()
        {
            (GameGeometry geometry, UserInput inputs) = DataLoader.LoadData();

            Context = new GameContext(geometry, inputs);

            _graph = new Commons.DfsWithHeuristic(Context, true);
        }
        

        public List<(string ringName, int direction)> Play()
        {
            return _graph.FindWaySma();
        }
        public AnalyseReport GetReport()
        {
            // return new AnalyseReport(_graph.Iterations, _graph.MaxOpenSize, _graph.MaxTotalSize, _graph.CurrentOpenSize);
            return new AnalyseReport(0, 0, 0,0);
        }
        public State ApplyMove(
            State state,
            string ringName,
            int direction)
        {
            return _graph.Rotate(
                state,
                ringName,
                direction);
        }
    }
}