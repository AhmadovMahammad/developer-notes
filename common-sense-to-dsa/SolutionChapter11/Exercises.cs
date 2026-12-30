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
            var first when first % 2 == 0 => [first, .. GetEvenNumbers(nums[1..])],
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

    public int IndexOfX(string word)
    {
        // Use recursion to write a function that accepts a string and returns the
        // first index that contains the character “x.” For example, the string,
        // "abcdefghijklmnopqrstuvwxyz" has an “x” at index 23. To keep things simple,
        // assume the string definitely has at least one “x.”

        if (word[0] == 'x')
        {
            return 0;
        }

        return IndexOfX(word[1..]) + 1;
    }

    public int UniquePaths(int rows, int columns)
    {
        // This problem is known as the “Unique Paths” problem: Let’s say you have
        // a grid of rows and columns. Write a function that accepts a number of rows
        // and a number of columns, and calculates the number of possible “shortest”
        // paths from the upper-leftmost square to the lower-rightmost square.
        // For example, here’s what the grid looks like with three rows and seven
        // columns. You want to get from the “S” (Start) to the “F” (Finish). 

        // By “shortest” path, I mean that at every step, you’re moving either one
        // step to the right or one step downward:
        // Again, your function should calculate the number of shortest paths.

        /*
           +---+---+---+---+---+---+---+
           | S |   |   |   |   |   |   |
           +---+---+---+---+---+---+---+
           |   |   |   |   |   |   |   |
           +---+---+---+---+---+---+---+
           |   |   |   |   |   |   | F |
           +---+---+---+---+---+---+---+
         */

        // lets say, we are on path of F, and to this point, we can come from 2 different locations, left of F = (3, 6) and top of F = (2, 6)
        // so, like a staircase problem, we can jump to (R, C) from (R - 1, C) and (R, C - 1) until start.

        // UniquePaths(3, 7) = UniquePaths(3, 6) + UniquePaths(2, 7) and based on these 2 points:
        // 1) UniquePaths(3, 6) = UniquePaths(2, 6) + UniquePaths(3, 5)
        // 2) UniquePaths(2, 7) = UniquePaths(1, 7) + UniquePaths(2, 6)

        // and lets think about first row or column case, if we are on row of 1, we can come to this point from only left,
        // and on the other hand, to first column, we can come from only top, not left.

        if (rows == 1 || columns == 1)
        {
            return 1;
        }

        return UniquePaths(rows, columns - 1) + UniquePaths(rows - 1, columns);
    }
}