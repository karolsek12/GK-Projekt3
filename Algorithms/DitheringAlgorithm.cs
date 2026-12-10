using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GK_Projekt3.Algorithms
{
    class DitheringAlgorithm
    {
        private Action<uint[], uint[], AlgorithmParams> _algorithm;
        private string _name;

        public DitheringAlgorithm(Action<uint[], uint[], AlgorithmParams> algorithm,string name)
        {
            _algorithm = algorithm;
            _name = name;
        }
        public Action<uint[], uint[], AlgorithmParams> Algorithm => _algorithm;
        public string Name => _name;


    }
}
