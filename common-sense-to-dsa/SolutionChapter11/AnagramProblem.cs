namespace SolutionChapter11;

public class AnagramProblem
{
    public List<string> AnagramsOf(string word)
    {
        List<string> anagrams = [];

        Stack<(string Made, string Remains)> stack = new Stack<(string Made, string Remains)>();

        stack.Push(("", word));

        while (stack.Count > 0)
        {
            (string made, string remains) = stack.Pop();

            if (remains.Length == 0)
            {
                anagrams.Add(made);
                continue;
            }

            for (int i = 0; i < remains.Length; i++)
            {
                string newMade = made + remains[i];

                string newRemains = remains.Remove(i, 1);

                stack.Push((newMade, newRemains));
            }
        }

        return anagrams;
    }
}