namespace LeetCode628
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();
            int[] nums = new int[rand.Next(3, 11)];
            //int[] products = new int[nums.Length - 2];
            //int maxProduct = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                nums[i] = rand.Next(-1000, 1000);
            }
            Console.WriteLine(MaximumProduct(nums));

        }
        static int MaximumProduct(int[] nums)
        {
            Array.Sort(nums);
            int n = nums.Length;

            return Math.Max( nums[n - 1] * nums[n - 2] * nums[n - 3], nums[0] * nums[1] * nums[n-1]);
        }
    }
}
