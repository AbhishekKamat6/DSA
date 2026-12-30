using System;
using System.Collections.Generic;
using System.Text;

namespace DSA.Arrays
{
    // leetcode 27
    public class Solution2
    {
        public int RemoveElement(int[] nums, int val)
        {

            int j = 0;

            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] != val)
                {
                    nums[j] = nums[i];
                    j = j + 1;
                }
            }

            return j;

        }
    }
}
