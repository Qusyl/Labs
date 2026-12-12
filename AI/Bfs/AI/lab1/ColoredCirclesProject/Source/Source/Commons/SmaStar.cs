using Source.Model;
namespace Source.Commons
{
    public partial class DfsWithHeuristic
    {
        private const int Infinity = int.MaxValue;
        private static int Compare(int f1, SmaNode a, int f2, SmaNode b)
        {
            int c = f1.CompareTo(f2);
            if (c != 0) return c;
            c = b.G.CompareTo(a.G);
            return c != 0 ? c : a.Id.CompareTo(b.Id);
        }

        private readonly SortedSet<SmaNode> _open =new(Comparer<SmaNode>.Create((a, b) => Compare(a.OpenF, a, b.OpenF, b)));
        private readonly SortedSet<SmaNode> _leaves =new(Comparer<SmaNode>.Create((a, b) => Compare(a.F, a, b.F, b)));
        private readonly Dictionary<string, SmaNode> _inMemory = new();
        private long _nextId;

        public List<(string ringName, int direction)> FindWaySma(
            int maxNodes = 1000, TestInfo currentTest = default,
            bool saveStats = true, int maxIterations = 1_000_000)
        {
            _open.Clear();
            _leaves.Clear();
            _inMemory.Clear();
            _nextId = 0;
            _removedNodes = 0;
            _statistic = new SearchStatistics();

            var actions = GetPossibleActions();
            int generated = 0;

            State start = _context.InputData.StartState;
            var root = new SmaNode { State = start, Key = ColorToString(start), Id = _nextId++ };
            root.F = CalculateHeuristic(start);
            _inMemory[root.Key] = root;
            _leaves.Add(root);
            SetOpen(root, root.F);

            while (_open.Count > 0 && _statistic.Iterations < maxIterations)
            {
                _statistic.Iterations++;

                SmaNode node = _open.Min!;
                if (node.OpenF == Infinity) break; 

                if (IsTarget(node.State))
                {
                    if (saveStats)
                    {
                        _statistic.TestInformation = currentTest;
                        _statistic.N = generated;
                        AnaliticSaver.SaveAnalitic(_statistic);
                    }
                    return BuildSmaPath(node, actions);
                }

                _open.Remove(node);

                
                List<int> toGenerate = node.Expanded
                    ? node.Forgotten.Keys.ToList()
                    : Enumerable.Range(0, actions.Count).ToList();

                foreach (int i in toGenerate)
                {
                    bool wasForgotten = node.Forgotten.Remove(i, out int oldF);

                    State next = Rotate(node.State, actions[i].ringName, actions[i].direction);
                    string key = ColorToString(next);
                    int g = node.G + 1;

                    if (_inMemory.TryGetValue(key, out var same))
                    {
                        if (same.G <= g) { continue; }
                        RemoveSubtree(same);       
                    }

                    var child = new SmaNode
                    {
                        State = next,
                        Key = key,
                        Parent = node,
                        ActionNum = i,
                        G = g,
                        Id = _nextId++
                    };

                   
                    if (!IsTarget(next) && g >= maxNodes - 1) { child.F = Infinity; }
                        
                    else
                        child.F = Math.Max(
                            wasForgotten ? oldF : node.F,
                            g + CalculateHeuristic(next));

                    _leaves.Remove(node);
                    node.Children[i] = child;
                    _inMemory[key] = child;
                    _leaves.Add(child);
                    SetOpen(child, child.F);
                    generated++;
                }

                node.Expanded = true;
                if (node.Children.Count == 0)
                {
                    
                    _leaves.Remove(node);
                    node.F = Infinity;
                    _leaves.Add(node);
                }
                else
                {
                    Backup(node);
                }

              
                while (_inMemory.Count > maxNodes)
                {
                    SmaNode? worst = _leaves.Max;
                    if (worst == root) worst = _leaves.Reverse().Skip(1).FirstOrDefault();
                    if (worst is null) break;
                    Forget(worst);
                }

                _statistic.MaxNodesInMemory = Math.Max(_statistic.MaxNodesInMemory, _inMemory.Count);
            }

            Console.WriteLine("Не найдено");
            return [];
        }

        private void SetOpen(SmaNode node, int f)
        {
            _open.Remove(node);   
            node.OpenF = f;
            _open.Add(node);
        }

       
        private void Backup(SmaNode? node)
        {
            while (node is { Expanded: true } && node.Children.Count > 0)
            {
                int best = node.Children.Values.Min(c => c.F);
                if (node.Forgotten.Count > 0) { best = Math.Min(best, node.Forgotten.Values.Min()); }
                    

                if (best == node.F) break;
                node.F = best; 
                node = node.Parent;
            }
        }

        private void Forget(SmaNode leaf)
        {
            SmaNode parent = leaf.Parent!;
            Detach(leaf);
            _removedNodes++;

            parent.Forgotten[leaf.ActionNum] = leaf.F;
            if (parent.Children.Count == 0)
            {
                parent.F = parent.Forgotten.Values.Min();
                _leaves.Add(parent);
            }
           
            SetOpen(parent, parent.Forgotten.Values.Min());
        }

        private void RemoveSubtree(SmaNode node)
        {
            foreach (var child in node.Children.Values.ToList())
                RemoveSubtree(child);

            SmaNode parent = node.Parent!;
            Detach(node);

            if (parent.Children.Count == 0)
            {
                parent.F = parent.Forgotten.Count > 0 ? parent.Forgotten.Values.Min() : Infinity;
                _leaves.Add(parent);
                if (parent.Forgotten.Count == 0 && parent.Expanded) { SetOpen(parent, Infinity); }
                    
            }
        }

        private void Detach(SmaNode node)
        {
            _open.Remove(node);
            _leaves.Remove(node);
            _inMemory.Remove(node.Key);
            node.Parent!.Children.Remove(node.ActionNum);
        }

        private static List<(string ringName, int direction)> BuildSmaPath(
            SmaNode node, List<(string ringName, int direction)> actions)
        {
            var path = new List<(string ringName, int direction)>();
            for (var n = node; n.Parent != null; n = n.Parent) { 
                path.Add(actions[n.ActionNum]); }
                
            path.Reverse();
            return path;
        }
    }
}





