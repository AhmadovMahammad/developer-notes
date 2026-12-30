using System.Text;

namespace SolutionChapter11;

internal abstract class Program
{
    public static void Main(string[] args)
    {
        // Staircase problem

        // StairCaseProblem stairCaseProblem = new StairCaseProblem();
        //
        // int stepsCount = stairCaseProblem.StairCase(4);
        //
        // Console.WriteLine(stepsCount);
        //
        // foreach (List<int> paths in stairCaseProblem.StairCasePaths(11))
        // {
        //     Console.WriteLine(string.Join(" ", paths));
        // }

        // Anagram problem

        // AnagramProblem anagramProblem = new AnagramProblem();
        //
        // List<string> anagrams = anagramProblem.AnagramsOf("abcd");
        //
        // foreach (string anagram in anagrams)
        // {
        //     Console.WriteLine(anagram);
        // }

        // Exercises

        Exercises exercises = new Exercises();

        // int count = exercises.NumberOfCharacters(["ab", "c", "def", "ghij"]);
        //
        // Console.WriteLine(count);


        // int[] evenNumbersOf = exercises.GetEvenNumbers([3, 2, 1, 4, 5, 2, 8]);
        //
        // Console.WriteLine(string.Join(", ", evenNumbersOf));


        // int n = 7;
        //
        // Console.WriteLine($"triangular value for element : {n} = {exercises.GetTriangular(n)}");


        // string word = "abcxabcx";
        //
        // int index = exercises.IndexOfX(word);
        //
        // Console.WriteLine(index);


        int uniquePaths = exercises.UniquePaths(3, 7);

        Console.WriteLine(uniquePaths);
    }
}