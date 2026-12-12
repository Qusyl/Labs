using Source.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Commons
{
    public sealed class SmaNode
    {
        public State State { get; set; }

        public string Key { get; set; }

        public SmaNode? Parent { get; set; }

        public int ActionNum { get; set; }

        public int F { get; set; }

        public int G { get; set; }

        public long Id { get; set; }

        public bool Expanded { get; set; }

        public int OpenF { get; set; }

        public readonly Dictionary<int, SmaNode> Children = new Dictionary<int, SmaNode>();

        public readonly Dictionary<int, int> Forgotten = new Dictionary<int, int>();


    }
}
