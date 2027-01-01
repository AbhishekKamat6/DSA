

// LEETCODE - 169 - WHO CANCELS WHOM

public class Solution5
{
    public int MajorityElement(int[] nums)
    {
        // [2,2,1,1,1,2,2]

        int count = 1;
        int adopt = nums[0];

        for (int i = 1; i < nums.Length; i++)
        {

            if (nums[i] != adopt)
            {
                if (count == 0)
                {
                    adopt = nums[i];
                }
                else
                {
                    count--;
                }
            }
            else if (nums[i] == adopt)
            {
                count++;
            }
        }

        return adopt;

    }
}

// Another way of solving it - using HASHING

public class Solution5v1
{
    public int MajorityElement(int[] nums)
    {
        var counts = new Dictionary<int, int>();

        foreach (int num in nums)
        {
            counts[num] = counts.GetValueOrDefault(num) + 1;

            if (counts[num] > nums.Length / 2)
            {
                return num;
            }
        }

        return -1; // never reached: a majority is guaranteed

    }
}