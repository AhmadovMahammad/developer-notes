using System.Text;

namespace SolutionChapter11;

internal abstract class Program
{
    public static void Main(string[] args)
    {
        // Staircase problem

        StairCaseProblem stairCaseProblem = new StairCaseProblem();

        int stepsCount = stairCaseProblem.StairCase(4);

        Console.WriteLine(stepsCount);

        foreach (List<int> paths in stairCaseProblem.StairCasePaths(11))
        {
            Console.WriteLine(string.Join(" ", paths));
        }

        // Anagram problem

        AnagramProblem anagramProblem = new AnagramProblem();

        List<string> anagrams = anagramProblem.AnagramsOf("abcd");

        foreach (string anagram in anagrams)
        {
            Console.WriteLine(anagram);
        }
    }
}