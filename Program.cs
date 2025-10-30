// You are a professional robber planning to rob houses along a street.
// Each house has a certain amount of money stashed, the only constraint
// stopping you from robbing each of them is that adjacent houses have
// security systems connected and it will automatically contact the police
// if two adjacent houses were broken into on the same night.
//Given an integer array nums representing the amount of money of each house,
//return the maximum amount of money you can rob tonight without alerting the police.

//Example 1:
//Input: nums = [1, 2, 3, 1]
//Output: 4
//Explanation: Rob house 1(money = 1) and then rob house 3 (money = 3).
//Total amount you can rob = 1 + 3 = 4.
//Example 2:
//Input: nums = [2, 7, 9, 3, 1]
//Output: 12
//Explanation: Rob house 1(money = 2), rob house 3 (money = 9) and rob house 5 (money = 1).
//Total amount you can rob = 2 + 9 + 1 = 12.

namespace HouseRobber
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter house money values separated by spaces: ");
            string input = Console.ReadLine();
            int[] nums = Array.ConvertAll(input.Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);

            int maxMoney = Rob(nums);
            Console.WriteLine($"\nMaximum amount you can rob tonight: {maxMoney}");
        }

      /*  public class Solution
        {
            public int Rob(int[] nums)
            {
                if (nums == null || nums.Length == 0) return 0;
                if (nums.Length == 1) return nums[0];

                int prev2 = nums[0];
                int prev1 = Math.Max(nums[0], nums[1]);

                for (int i = 2; i < nums.Length; i++)
                {
                    int current = Math.Max(prev1, prev2 + nums[i]);
                    prev2 = prev1;
                    prev1 = current;
                }

                return prev1;
            }
        }
      */

        static int Rob(int[] nums)
        {
            if (nums.Length == 0) return 0;
            if (nums.Length == 1) return nums[0];

            int prev2 = 0; //max money if we skip the previous house (house i-2)
            int prev1 = 0; //max money up to previous house (house i-1)

            foreach (int money in nums)
            {
                int temp = prev1; //store previous value temporarily
                //choose the better option:
                //-rob this house (prev2 +money)
                //-or skip it(prev1)

                prev1 = Math.Max(prev2 + money, prev1);

                //move the window forward
                prev2 = temp;
            }
            return prev1;
        }
    }
}