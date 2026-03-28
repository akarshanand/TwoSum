using System;

namespace TwoSum
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] input = new int[5] {-1,-2,-3,-4,-5};
            int[] output = new int[2];
            output = TwoSum(input, -8);
            for(int i=0; i<output.Length;i++)
                Console.WriteLine(output[i]);
        }
        public static int[] TwoSum(int[] nums, int target)
        {
            int i = 0, j = nums.Length - 1;
            int[] stage = new int[j + 1];
            for (i = 0; i < j + 1; i++)
            {
                stage[i] = nums[i];
            }
            Array.Sort(stage);
            i = 0;
            while (stage[i] + stage[j] != target)
            {
                if (stage[i] + stage[j] > target)
                {
                    j--;
                }
                else
                {
                    i++;
                }
            }
            int num1 = stage[i], num2 = stage[j];
            j = nums.Length - 1;
            int[] result = new int[2];
            for (i = 0; nums[i] != num1; i++)
            {

            }
            result[0] = i;
            for (i = j; nums[i] != num2; i--)
            {

            }
            result[1] = i;
            return result;
        }
    }
}
