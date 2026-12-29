using System;
using System.Collections.Generic;
using System.Text;

namespace DSA.Arrays
{
    public class Solution
    {
       public int RemoveDuplicates(int[] nums)
        {
            int x = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] > nums[x])
                {
                    x = x + 1;
                    nums[x] = nums[i];
                }
            }
            return x + 1;
        }
    }
}
