namespace Advanced_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
            foreach (int grade in grades)
            {
                Console.WriteLine(grade);
            }
            Console.WriteLine($"count: {grades.Count}");
            Console.WriteLine($"first: {grades[0]} last: {grades[^1]}");
            grades.Sort();
            Console.WriteLine("=== after sorting ===");
            foreach (int grade in grades)
            {
                Console.WriteLine(grade);
            }
            grades.Find(x => x > 90);
            grades.FindAll(x => x < 75);
            grades.RemoveAll(x => x < 75);
            grades.Contains(100);
            List<string> stringGrades = new();
            foreach (int grade in grades)
            {
                stringGrades.Add($"Grade: {grade}");
            }
            #endregion

            #region Exercise 2
            SortedList<int, string> leaderBoard = new()
            {
                [500] = "Ahmed",
                [200] = "Sara",
                [800] = "Ali",
                [350] = "Mona"
            };
            foreach (var entry in leaderBoard)
            {
                Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
            }
            Console.WriteLine(leaderBoard.Keys[0]);
            Console.WriteLine(leaderBoard.Values[0]);
            Console.WriteLine(leaderBoard.ContainsKey(500));
            leaderBoard.TryGetValue(999, out string? value);
            leaderBoard.Remove(200);
            Console.WriteLine("=== updated leaderboard ===");
            foreach (var entry in leaderBoard)
            {
                Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
            }
            #endregion

            #region Exercise 3
            Dictionary<string, long> contacts = new()
            {
                ["Alice"] = 1234567890,
                ["Bob"] = 9876543210,
                ["Charlie"] = 5555555555,
                ["David"] = 1111111111
            };
            contacts["Eve"] = 2222222222;
            try
            {
                contacts.Add("Bob", 9876543210);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            Console.WriteLine(contacts.TryAdd("Bob", 9876543210));
            // Console.WriteLine(contacts["Marie"]); // throws KeyNotFoundException
            if (contacts.TryGetValue("Marie", out long phoneNumber))
            {
                Console.WriteLine($"phone number: {phoneNumber}");
            }
            else
            {
                Console.WriteLine("Not found");
            }
            foreach(var contact in contacts.Keys)
            {
                Console.Write($"{contact} ");
            }
            Console.WriteLine();
            foreach (var contact in contacts.Values)
            {
                Console.Write($"{contact} ");
            }
            Console.WriteLine();
            #endregion

            #region Exercise 4
            HashSet<string> uniqueEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "ahmed@test.com", 
                "AHMED@test.com", 
                "sara@test.com", 
                "Sara@Test.Com"
            };
            Console.WriteLine(uniqueEmails.Count); // output: 2 because hashset ignores repetitions

            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };
            HashSet<int> unionWith = new HashSet<int>(setA);
            HashSet<int> intersectWith = new HashSet<int>(setA);
            HashSet<int> exceptWith = new HashSet<int>(setA);
            HashSet<int> subset = new HashSet<int> { 1, 2 };
            unionWith.UnionWith(setB);
            intersectWith.IntersectWith(setB);
            exceptWith.ExceptWith(setB);
            Console.WriteLine("=== Union ===");
            foreach (int num in unionWith)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();
            Console.WriteLine("=== Intersect ===");
            foreach (int num in intersectWith)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();
            Console.WriteLine("=== Except ===");
            foreach (int num in exceptWith)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();
            Console.WriteLine(subset.IsSubsetOf(setA));
            #endregion

            #region Exercise 5
            Queue<string> docs = new Queue<string>();
            docs.Enqueue("Report.pdf");
            docs.Enqueue("Invoice.pdf");
            docs.Enqueue("Letter.docx");
            docs.Enqueue("Resume.pdf");
            docs.Enqueue("Photo.jpg");
            foreach (string doc in docs)
            {
                Console.Write($"{doc} ");
            }
            Console.WriteLine(docs.Count);
            Console.WriteLine(docs.Peek());
            while (docs.Count > 0)
            {
                string dequeued= docs.Dequeue();
                Console.WriteLine($"Printing: [{dequeued}]");
            }
            docs.TryDequeue(out string? result); // nothing happens

            #endregion

            #region Exercise 6
            Stack<string> browserHistory = new Stack<string>();
            browserHistory.Push("google.com");
            browserHistory.Push("github.com");
            browserHistory.Push("stackoverflow.com");
            browserHistory.Push("youtube.com");
            browserHistory.Push("claude.ai");

            Console.WriteLine(browserHistory.Peek());
            Console.WriteLine(browserHistory.Pop());
            Console.WriteLine(browserHistory.Pop());
            Console.WriteLine(browserHistory.Pop());
            Console.WriteLine(browserHistory.Peek());

            Stack<string> empty = new Stack<string>();
            Console.WriteLine(empty.TryPop(out string? popped)); // nothing happens
            #endregion
        }
    }
}
