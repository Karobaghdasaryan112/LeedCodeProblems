namespace ConsoleApp5;

public abstract class PalindromicHelper
{
    public static string FindLongestPalindromicSubSting(string input)
    {
        if(string.IsNullOrEmpty(input))
            throw new ArgumentNullException(nameof(input),"input cannot be null or empty");
        
        var longestLength = 1;
        var longestStart = 0;
        for (var index = 0; index < input.Length; index++)
        {
            SolveCenter(
                input,
                index,
                index,
                ref longestLength,
                ref longestStart);
            
            SolveCenter(
                input,
                index,
                index + 1,
                ref longestLength,
                ref longestStart);
        }
        
        return input.Substring(longestStart, longestLength);
    }

    private static void SolveCenter(
        string input,
        int left,
        int right,
        ref int longestLength,
        ref int longestStart)
    {
        while (left >= 0 && right < input.Length &&
               input[left] == input[right])
        {
            var currentLength = right - left + 1;

            if (currentLength > longestLength)
            {
                longestLength = currentLength;
                longestStart = left;
            }

            left--;
            right++;
        }   
    }
}