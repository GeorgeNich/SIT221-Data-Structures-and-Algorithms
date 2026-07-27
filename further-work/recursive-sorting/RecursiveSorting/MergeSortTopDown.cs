using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vector
{
    class MergeSortTopDown : ISorter                
    {
        private void MergeSort<K>(K[] sequence, IComparer<K> comparer)      
        {
            int n = sequence.Length;
            int first;                 //compares and adds to the sequence the ordered elements it seperates and solves/sorts for.
            int second;
            if (n < 2) return;

            if (n % 2 == 0)
            {
                first = n / 2;              // if length is an equal number create 2 even lengthed variables
                second = n / 2;
            }else
            {
                first = n / 2 + 1;      // if length is not even make adjustment and add an extra slot by adding 1 to the
                second = n / 2;         // division for 'first' to accomadate for odd numbers.
            }

            K[] left = new K[first];    // generic array 'left' accepts size of 'first' int variable 
            K[] right = new K[second];  // generic array 'right' accepts size of 'second' int variable 

            Array.Copy(sequence, 0, left, 0, first);        // copy sequence to 'left' generic data list
            Array.Copy(sequence, first, right, 0, second);  // copy sequence from after value of first and add them to 'right'

            MergeSort(left, comparer);      // Mergesort call recursively left[] using comparer
            MergeSort(right, comparer);     // Mergesort call recursively right[] using comparer

            // merge the results using merge method
            merge(left, right, sequence, comparer);
        }

        private void merge<K>(K[] sequence1, K[] sequence2, K[] sequence, IComparer<K> comparer)  // merge method
        {
            int i = 0, j = 0;               // 2 variables initialised at 0 for the loop

            while (i + j < sequence.Length) // condition for if i and j were still within the limits of sequence
            {
                if (j == sequence2.Length || (i < sequence1.Length && comparer.Compare(sequence1[i], sequence2[j]) < 0))    // check if i is smaller then j
                {
                    sequence[i + j] = sequence1[i++]; // if sequence1 is a smaller valuer then sequence2 add value from sequence1
                }
                else
                {
                    sequence[i + j] = sequence2[j++]; // if sequence2 is a smaller value then sequence1 add value from sequence2
                }
            }
        }
        public void Sort<K>(K[] sequence, IComparer<K> comparer) where K : IComparable<K>
        {
            if (comparer == null) comparer = Comparer<K>.Default;
            MergeSort(sequence, comparer);                              //call mergesort within sort
        }
    }
}
