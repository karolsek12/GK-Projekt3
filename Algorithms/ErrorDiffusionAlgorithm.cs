using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GK_Projekt3.Algorithms
{
    public static class ErrorDiffusionAlgorithm
    {
        public static void ErrorDiffusionDithering(uint[] original, uint[] altered, AlgorithmParams algParams)
        {
            int[] k = [algParams.kb, algParams.kg, algParams.kr];
            int width = algParams.width;
            double strength = algParams.errorStrength;
            double col;
            double alteredCol;
            uint mask = 0x000000FF;
            int size = original.Length;
            uint[] buckets;
            int[] closest = new int[256];
            int bucketNum;
            int n;
            int row;

            double[,] exact = new double[size,3];
            double error;

            for(int i = 0; i < size; i++)
            {
                exact[i, 0] = mask & original[i];
                exact[i, 1] = (((mask << 8) & original[i]) >> 8);
                exact[i,2] = (((mask << 16) & original[i]) >> 16);
            }

            for (int c = 0; c < k.Length; c++)
            {
                n = k[c];
                buckets = new uint[n];

                for (uint i = 0; i < n; i++)
                {
                    buckets[i] = (i * 255) / (uint)(n - 1);
                }
                bucketNum = 0;
                for (int i = 0; i <= 255; i++)
                {
                    while (bucketNum < n - 1 && Math.Abs(i - buckets[bucketNum]) > Math.Abs(i - buckets[bucketNum + 1]))
                        bucketNum++;

                    closest[i] = bucketNum;
                }

                for (int i = 0; i < size; i++)
                {
                    col = Math.Clamp(exact[i, c],0.0,255.0);

                    alteredCol = buckets[closest[(int)col]];

                    exact[i, c] = alteredCol;

                    error = col - alteredCol;

                    error *= strength;

                    row = i % width;

                    if(row < width -1 && i+1 < size)
                    {
                        exact[i + 1,c] += error * (7.0 / 16.0); //right
                    }

                    if(row > 0 && i + width -1 < size)
                    {
                        exact[i + width - 1, c] += error * (3.0 / 16.0); // left under
                    }

                    if(i + width < size)
                    {
                        exact[i + width, c] += error * (5.0 / 16.0); // center under
                    }

                    if (row < width -1 &&  i + width + 1 < size)
                    {
                        exact[i + width + 1, c] += error * (1.0 / 16.0); // right under
                    }

                }
            }

            for(int i = 0; i < size; i++)
            {
                altered[i] = 0xFF000000; //setting the alpha channel in BGRA3
                altered[i] |=  Math.Clamp((uint)exact[i, 0],0,255);
                altered[i] |= (Math.Clamp((uint)exact[i, 1], 0, 255) << 8);
                altered[i] |= (Math.Clamp((uint)exact[i, 2], 0, 255) << 16);

            }

        }

    }
}
