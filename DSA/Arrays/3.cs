using System;
using System.Collections.Generic;
using System.Text;

namespace DSA.Arrays
{
    // leetcode 344

    public class Solution3
    {
        public void ReverseString(char[] s)
        {


            int i = 0;
            int j = s.Length - 1;

            while (i <= j)
            {
                var temp = s[i];

                s[i] = s[j];
                s[j] = temp;
                i++;
                j--;

            }

        }
    }

}
