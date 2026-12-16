using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GK_Projekt3.Algorithms
{
    public static class OrderedDitheringAlgorithm
    {
        public static void OrderedDithering(uint[] original, uint[] altered, AlgorithmParams algParams,bool random)
        {
            int[] k = [algParams.kb, algParams.kg, algParams.kr];
            int size = original.Length;
            int width = algParams.width;
            int collumn;
            int row;
            int dcol;
            int dre;
            int n = 0;
            int n2;
            int[] possible = [2, 3, 4, 6, 8, 12, 16];
            uint[,] D;
            uint mask = 0x000000FF;
            double[,] exact = new double[size, 3];
            double col;
            double alteredCol;
            int di, dj;
            Random rand = new Random();
            uint[] buckets;

            for (int i = 0; i < size; i++)
            {
                exact[i, 0] = mask & original[i];
                exact[i, 1] = (((mask << 8) & original[i]) >> 8);
                exact[i, 2] = (((mask << 16) & original[i]) >> 16);
            }


            for (int c = 0; c < k.Length; c++)
            {
                buckets = new uint[k[c]];

                for (uint i = 0; i < k[c]; i++)
                {
                    buckets[i] = (i * 255) / (uint)(k[c] - 1);
                }

                for (int i = 0; i < possible.Length; i++)
                {
                    if (possible[i] * possible[i] * (k[c]-1) >= 256)
                    {
                        n = possible[i];
                        break;
                    }
                }
                n2 = n * n;
                D = GetDitheringMatrix(n);

                for (int i = 0; i < size; i++)
                {
                    row = i / width;
                    collumn = i % width;

                    col = exact[i, c] * (n2*(k[c]-1))/255.0; // scaling so that division by n2 can get k[c] -1 values
                    dcol = (int)col / n2;
                    dre = (int)col % n2;

                    if (random)
                    {
                        di = (int)rand.NextInt64(0, n);
                        dj = (int)rand.NextInt64(0, n);
                    }
                    else
                    {
                        di = row % n;
                        dj = collumn % n;
                    }

                    if (dre > D[di, dj])
                        dcol += 1; 

                    alteredCol = buckets[dcol];

                    exact[i, c] = alteredCol;
                }

            }

            for (int i = 0; i < size; i++)
            {
                altered[i] = 0xFF000000; //setting the alpha channel in BGRA3
                altered[i] |= Math.Clamp((uint)exact[i, 0], 0, 255);
                altered[i] |= (Math.Clamp((uint)exact[i, 1], 0, 255) << 8);
                altered[i] |= (Math.Clamp((uint)exact[i, 2], 0, 255) << 16);

            }
        }


        public static void OrderedDitheringRandom(uint[] original, uint[] altered, AlgorithmParams algParams)
        {
            OrderedDithering(original,altered, algParams, true);
        }

        public static void OrderedDitheringRelative(uint[] original, uint[] altered, AlgorithmParams algParams)
        {
            OrderedDithering(original, altered, algParams, false);
        }

        private static uint[,] GetDitheringMatrix(int n) {
            uint[,] D;
            if (n == 2)
            {
                D = new uint[2,2];
                D[0, 0] = 3;
                D[0, 1] = 1;

                D[1, 0] = 0;
                D[1, 1] = 2;
                return D;
            }

            if(n == 3)
            {
                D = new uint[3, 3];
                D[0, 0] = 7;
                D[0, 1] = 2;
                D[0, 2] = 6;

                D[1, 0] = 4;
                D[1, 1] = 0;
                D[1, 2] = 1;

                D[2, 0] = 3;
                D[2, 1] = 8;
                D[2, 2] = 5;
                return D;
            }

            if (n!= 4 && n!= 6 && n!= 8 && n!=12 && n!=16)
                throw new ArgumentException($"A dithering matrix of size {n} is impossible!");


            int half = n / 2;

            D = new uint[n, n];
            uint[,] d4 = GetDitheringMatrix(half);
            MultMatrix(d4, 4);

            for(int i = 0; i < half; i++)
            {
                for(int j = 0;j< half; j++)
                {
                   D[i, j] = d4[i, j];
                   D[half + i, j] = d4[i, j] + 3;
                   D[i, half + j] = d4[i, j] + 2;
                   D[half + i, half + j] = d4[i, j] + 1;
                }
            }


            return D;
        }

        private static void MultMatrix(uint[,] m, uint a)
        {
            int n = m.GetLength(0);
            for(int i = 0; i < n; i++)
            {
                for(int j = 0;j<n; j++)
                {
                    m[i, j] *= a;
                }
            }
        }


    }
}
