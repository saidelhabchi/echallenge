using System;
using System.Collections.Generic;
using System.Text;

namespace echallenge
{
    internal class Result
    {
        /*
     * Complete the 'getAllowedRequests' function below.
     *
     * The function is expected to return an INTEGER_ARRAY.
     * The function accepts following parameters:
     * 1. INTEGER_ARRAY user
     * 2. INTEGER_ARRAY timestamp
     * 3. INTEGER k
     */

        public static List<int> getAllowedRequests(List<int> user, List<int> timestamp, int k)
        {
            int n = user.Count;
            var result = new List<int>(n);
            var userWin = new Dictionary<int, Queue<int>>();
            for (int i = 0; i < n; i++)
            {
                int u = user[i];
                int t = timestamp[i];
                if (!userWin.TryGetValue(u, out var q))
                {
                    q = new Queue<int>();
                    userWin[u] = q;
                }
                while (q.Count > 0 && q.Peek() <= t - 60)
                {
                    q.Dequeue();
                }
                if (q.Count < k)
                {
                    q.Enqueue(t);
                    result.Add(1);
                }
                else
                {
                    result.Add(0);
                }
            }
            return result;

        }
    }
}
