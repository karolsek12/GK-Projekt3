using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GK_Projekt3.Algorithms
{
    public static class AverageDitheringAlgorithm
    {
        public static void AverageDithering(uint[] original, uint[] altered, AlgorithmParams algParams)
        {
            int[] k = [algParams.kb, algParams.kg, algParams.kr]; 
            uint col;
            uint alteredCol;
            uint mask = 0x000000FF;
            int size = original.Length;
            uint[] buckets;
            int[] closest = new int[256];
            int bucketNum;
            int n;

            for (int c = 0; c < k.Length; c++)
            {
                n = k[c];
                buckets = new uint[n];

                for(uint i = 0; i < n; i++)
                {
                    buckets[i] = (i * 255) / (uint)(n - 1);
                }
                bucketNum = 0;
                for(int i = 0; i <= 255; i++)
                {
                    while (bucketNum < n - 1 && Math.Abs(i - buckets[bucketNum]) > Math.Abs(i - buckets[bucketNum + 1]))
                        bucketNum++;

                    closest[i] = bucketNum;
                }

                for (int i = 0; i < size; i++)
                {
                    col = (original[i] & (mask << (8 * c))) >> (8 * c); //WriteableBitmap uses BGRA3

                    alteredCol = buckets[closest[col]];

                    altered[i] |= (alteredCol << (8 * c));
                    altered[i] |= 0xFF000000; //setting the alpha channel in BGRA3
                }

               
            }  

        }


    }
}
