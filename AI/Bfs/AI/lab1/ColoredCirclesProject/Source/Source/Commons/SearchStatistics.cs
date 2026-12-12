using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Source.Commons
{
    public class SearchStatistics
    {
        public TestInfo TestInformation { get; set; }
        public int MaxNodesInMemory { get; set; }

        public int N { get; set; }

        public int Iterations { get; set; }
    }
}