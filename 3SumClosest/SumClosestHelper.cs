namespace _3SumClosest;

/// <summary>
///Given an integer array nums of length n and an integer target,
/// find three integers at distinct indices in nums such that the sum is closest to target
/// </summary>
public class SumClosestHelper
{
    public int ThreeSumCLosest(int[] nums, int target)
    {
        nums.Sort();
        var closest = nums[0] + nums[1] + nums[2];
        for (var index = 0; index < nums.Length - 1; index++)
        {
            var firstNumber = nums[index];
            var left = index + 1;
            var right = nums.Length - 1;
            while (left != right)
            {
                var newResult = firstNumber + nums[right] + nums[left];
                closest = Math.Abs(target - newResult) > Math.Abs(target - closest) ? closest : newResult;

                if (newResult > target)
                    right--;
                else if (newResult < target)
                    left++;
                else
                    return target;
            }
        }
        return closest;
    }
}