using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GK_Projekt3.Algorithms
{
    public static class PopularityDitheringAlgorithm
    {
        private static int colAmount = 256 * 256 * 256;
        private static int[] map = new int[colAmount]; // pre allocating big array, will cleaned on every use
        private static uint[] closest = new uint[colAmount]; // pre allocating big array, doesnt need cleaning

        private static void CleanMap(List<uint> distinct)
        {
            for (int i = 0; i < distinct.Count; i++)
            {
                map[distinct[i]] = 0;
            }
        }

        public static void PopularityDithering(uint[] original, uint[] altered, AlgorithmParams algParams)
        {
            int k = algParams.k;     
            PriorityQueue<(uint, int), int> minHeap = new PriorityQueue<(uint, int), int>();
            uint colorMask = 0x00FFFFFF;
            uint col;
            int size = original.Length;
            uint[] palette = new uint[k];
            List<uint> distinct = new List<uint>();

            for (int i = 0; i < size; i++)
            {
                col = original[i] & colorMask;
                if (map[col] == 0)
                    distinct.Add(col);
                map[col]++;
            }

            if (distinct.Count <= k)
            {
                for (int i = 0; i < size; i++)
                {
                    altered[i] = original[i];
                }
                CleanMap(distinct); // cleaning big array for future reuse
                return;
            }

            for (int i = 0; i < distinct.Count; i++)
            {

                if (minHeap.Count < k)
                {
                    minHeap.Enqueue((distinct[i], map[distinct[i]]), map[distinct[i]]);
                }
                else if (minHeap.Peek().Item2 < map[distinct[i]])
                {
                    minHeap.Dequeue();
                    minHeap.Enqueue((distinct[i], map[distinct[i]]), map[distinct[i]]);
                }
            }


            int kk = 0;

            while (minHeap.Count > 0)
            {
                palette[kk] = minHeap.Dequeue().Item1;
                kk++;
            }

            Parallel.ForEach(distinct,(i) =>
            {
                long minDist = int.MaxValue;
                long minID = 0;

                for (int j = 0; j < k; j++)
                {
                    long redDist = (long)((0x00FF0000 & palette[j]) >> 16) - (long)((0x00FF0000 & i) >> 16);
                    long greenDist = (long)((0x0000FF00 & palette[j]) >> 8) - (long)((0x0000FF00 & i) >> 8);
                    long blueDist = (long)(0x000000FF & palette[j]) - (long)(0x000000FF & i);

                    long dist = redDist * redDist + greenDist * greenDist + blueDist * blueDist;

                    if (dist < minDist)
                    {
                        minDist = dist;
                        minID = j;
                    }

                }

                closest[i] = palette[minID];

            });

            Parallel.For(0, size, (i) =>
            {
                altered[i] = 0xFF000000 | closest[original[i] & colorMask];
            });

            CleanMap(distinct);
        }

    }
}
