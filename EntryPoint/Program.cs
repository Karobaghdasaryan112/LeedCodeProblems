using _3SumClosest;

namespace EntryPoint
{
    using ConsoleApp5;

    public abstract class Program
    {
        public static void Main(string[] args)
        {
            //Longest PalindromicSubString.
            var input = Console.ReadLine();
            var result = PalindromicHelper.FindLongestPalindromicSubSting(input);
            //Longest PalindromicSubString.

            //ClosestThreeSum
            var closestHelper = new SumClosestHelper();
            closestHelper.ThreeSumCLosest([-1, 2, 1, -4], 1);
            //ClosestThreeSum
        }
    }
}