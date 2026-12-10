using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GK_Projekt3
{
    public struct AlgorithmParams
    {
        public int kr;
        public int kg;
        public int kb;
        public long k;
        public int width;
        public double errorStrength;

        public AlgorithmParams(int kr, int kg, int kb, long k,int width,double errorStrength)
        {
            this.kr = kr;
            this.kg = kg;
            this.kb = kb;
            this.k = k;
            this.width = width;
            this.errorStrength = errorStrength;
        }
    }

    public static  class Constants
    {

    }
}
