using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vector
{
    class MergeSortBottomUp : ISorter
    {
        public static void merge<K>(K[] in1, K[] out1, IComparer<K> comparer, int start, int inc)
        {
            int end1 = Math.Min(start + inc, in1.Length);    // boundary 1
            int end2 = Math.Min(start + 2 * inc, in1.Length); // Boundary 2
            int x = start;
            int y = start + inc;
            int z = start;

            while (x < end1 && y < end2)
            {
                if (comparer.Compare(in1[x], in1[y]) < 0)  // if x is less then y
                {
                    out1[z++] = in1[x++]; // add value inside index of in1 at x index
                }
                else
                {
                    out1[z++] = in1[y++]; // add value inside of in1 at y index
                }
                
            }
            if (x < end1)
            {
                Array.Copy(in1, x, out1, z, end1 - x);   // copy x to z
            }
            else if (y < end2)
            {
                Array.Copy(in1, y, out1, z, end2 - y); // copy y to z
            }
        }

        public static void MergeSortbottomup<K>(K[] original, IComparer<K> comparer)
        {
            int n = original.Length; 
            K[] src = original;  // src is the original array
            K[] dest = new K[n]; // new temporary array
            K[] temp;           // used for swapping

            for (int i = 1; i < n; i *= 2)      // each iteration sorts all runs of length i
            {
                for (int j = 0; j < n; j += 2*i) // each iteration merges 2 run of length i 
                {
                    merge(src, dest, comparer, j, i);   // merge from source to destination
                
                }
                temp = src;   
                src = dest;         // reverse roles of the arrays.
                dest = temp;

            }
            if (original != src)
            {
                Array.Copy(src, 0, original, 0, n); // if the generic vectors are not the same, copy the result of the original array
                                                    //  To the src array
            }
        }


        public void Sort<K>(K[] sequence, IComparer<K> comparer) where K : IComparable<K>
        {
            if (comparer == null) comparer = Comparer<K>.Default;
            MergeSortbottomup(sequence, comparer);
        }

    }
}
