namespace Challenge_Lab_5._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] elements = [4, 1, 2, 1, 2];
            Console.WriteLine(FindUniqueElement(elements));
        }

        static int FindUniqueElement(int[] elements)
        {
            Dictionary<int, int> elementCounts = new();
            foreach (int element in elements)
            {
                if(elementCounts.ContainsKey(element))
                    elementCounts[element]++;
                else
                    elementCounts[element] = 1;
            }
            return elementCounts.Keys.Where(key => elementCounts[key] == 1).First();
        }
    }
}
