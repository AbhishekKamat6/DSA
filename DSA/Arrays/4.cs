using System;
using System.Collections.Generic;
using System.Text;

namespace DSA.Arrays
{
    // leetcode 121

    public class Solution
    {
        public int MaxProfit(int[] prices)
        {

            int maxProfit = 0;
            int min = prices[0];

            for (int i = 1; i < prices.Length; i++)
            {

                if (prices[i] < min)
                {
                    min = prices[i];
                }

                if (prices[i] - min > maxProfit)
                {
                    maxProfit = prices[i] - min;
                }
            }

            return maxProfit;

        }
    }

}
