using System;
namespace UrbanUI.WPF.Tools
{
   /// <summary>Scores how well a short query matches a candidate string, for search-as-you-type lists.</summary>
   public static class FuzzyMatcher
   {
      private const int MatchScore = 10;
      private const int ConsecutiveBonus = 15;
      private const int WordStartBonus = 20;
      private const int SkipPenalty = 1;
      /// <summary>
      /// Scores a query against a candidate. Every query character must appear in the candidate in order (case-insensitive).
      /// </summary>
      /// <param name="query">The text typed by the user. A null or empty query scores 1.</param>
      /// <param name="candidate">The text to search. A null candidate scores 0.</param>
      /// <returns>0 when the query does not match, otherwise a positive score where higher is a better match.</returns>
      public static int Score(string query, string candidate)
      {
         if (string.IsNullOrEmpty(query))
         {
            return 1;
         }
         if (candidate == null)
         {
            return 0;
         }
         string q = query.ToUpperInvariant();
         string c = candidate.ToUpperInvariant();
         int score = 0;
         int queryIndex = 0;
         int previousMatch = -2;
         int skipped = 0;
         for (int i = 0; i < c.Length && queryIndex < q.Length; i++)
         {
            if (c[i] == q[queryIndex])
            {
               score += MatchScore;
               if (previousMatch == i - 1)
               {
                  score += ConsecutiveBonus;
               }
               if (IsWordStart(c, i))
               {
                  score += WordStartBonus;
               }
               previousMatch = i;
               queryIndex++;
            }
            else
            {
               skipped++;
            }
         }
         if (queryIndex < q.Length)
         {
            return 0;
         }
         return Math.Max(1, score - skipped * SkipPenalty);
      }
      private static bool IsWordStart(string text, int index)
      {
         if (index == 0)
         {
            return true;
         }
         char previous = text[index - 1];
         return previous == ' ' || previous == '-' || previous == '_' || previous == '.';
      }
   }
}
