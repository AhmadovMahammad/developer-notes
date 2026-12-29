namespace SolutionChapter11;

public class Exercises
{
    public int NumberOfCharacters(string[] words)
    {
        /*
             Use recursion to write a function that accepts an array of strings and
             returns the total number of characters across all the strings. For example,
             if the input array is ["ab", "c", "def", "ghij"], the output should be 10 since there
             are 10 characters in total.
         */

        if (words.Length == 1)
        {
            return words[0].Length;
        }

        return words[0].Length + NumberOfCharacters(words[1..]);
    }

    public int[] GetEvenNumbers(int[] nums)
    {
        /*
            Use recursion to write a function that accepts an array of numbers and
            returns a new array containing just the even numbers.
        */

        if (nums.Length == 0)
        {
            return [];
        }

        return nums[0] switch
        {
            int first when first % 2 == 0 => [first, ..GetEvenNumbers(nums[1..])],
            _ => [..GetEvenNumbers(nums[1..])]
        };
    }
}