namespace SolutionChapter11;

public class Exercises
{
    public int NumberOfCharacters(string[] words)
    {
        // Use recursion to write a function that accepts an array of strings and
        // returns the total number of characters across all the strings. For example,
        // if the input array is ["ab", "c", "def", "ghij"], the output should be 10 since there
        // are 10 characters in total.

        if (words.Length == 1)
        {
            return words[0].Length;
        }

        return words[0].Length + NumberOfCharacters(words[1..]);
    }

    public int[] GetEvenNumbers(int[] nums)
    {
        // Use recursion to write a function that accepts an array of numbers and
        // returns a new array containing just the even numbers.

        if (nums.Length == 0)
        {
            return [];
        }

        return nums[0] switch
        {
            int first when first % 2 == 0 => [first, .. GetEvenNumbers(nums[1..])],
            _ => [.. GetEvenNumbers(nums[1..])],
        };
    }

    public int GetTriangular(int n)
    {
        // There is a numerical sequence known as “Triangular Numbers.” The
        // pattern begins as 1, 3, 6, 10, 15, 21, and continues onward with the Nth
        // number in the pattern, which is N plus the previous number. For example,
        // the 7th number in the sequence is 28, since it’s 7 (which is N) plus 21
        // (the previous number in the sequence). Write a function that accepts a
        // number for N and returns the correct number from the series. That is, if
        // the function was passed the number 7, the function would return 28.

        if (n == 1)
        {
            return 1;
        }

        // for 1st, return 1, for other elements, lets say for 2nd element, is equal to, N + previous num.

        return n + GetTriangular(n - 1);

        // for 7, is equal to , 7 + getTriangular(6), and for 6th element is equal to, 6 + getTriangular(5)
    }
}
