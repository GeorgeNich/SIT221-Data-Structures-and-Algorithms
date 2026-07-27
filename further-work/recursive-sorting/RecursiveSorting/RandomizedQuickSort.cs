using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vector
{
    class RandomizedQuickSort : ISorter     // Randomised quicksort
    {
        private void Quicksort<K>(K[] sequence, IComparer<K> comparer, int A, int B)
        {
            if (A >= B)     // if A > B
                return;
            int left = A;       // smaller
            int right = B - 1;  // larger
            K pivot = sequence[B];
            K temp;
            while (left <= right)
            {
                while (left <= right && comparer.Compare(sequence[left], pivot) < 0) left++; // scan until value equal or larger then pivot

                while (left <= right && comparer.Compare(sequence[right], pivot) > 0) right--; // scan until value equal or less then pivot

                if (left <= right)  // if left is <= right
                {
                    temp = sequence[left];          
                    sequence[left] = sequence[right];       // make the swap
                    sequence[right] = temp;
                    left++;  // left ++ to sort the next     (left to right)
                    right--;   // right-- to sort the next    (right to left)
                }
            }
            temp = sequence[left]; //put pivot into final place
            sequence[left] = sequence[B];
            sequence[B] = temp; //put pivot into final place

            Quicksort(sequence, comparer, A, left - 1);                 //compare left 
            Quicksort(sequence, comparer, left + 1, B);                 //compare right
        }

        public void Sort<K>(K[] sequence, IComparer<K> comparer) where K : IComparable<K>
        {
            if (comparer == null) comparer = Comparer<K>.Default;
            Quicksort(sequence, comparer, 0, sequence.Length - 1);
        }
    }
}
