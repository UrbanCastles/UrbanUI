using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tools;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class FuzzyMatcherTests
   {
      [TestMethod]
      public void NullOrEmptyQueryScoresOne()
      {
         Assert.AreEqual(1, FuzzyMatcher.Score(null, "anything"));
         Assert.AreEqual(1, FuzzyMatcher.Score(string.Empty, "anything"));
         Assert.AreEqual(1, FuzzyMatcher.Score(string.Empty, null));
      }
      [TestMethod]
      public void NullCandidateScoresZero()
      {
         Assert.AreEqual(0, FuzzyMatcher.Score("a", null));
      }
      [TestMethod]
      public void MissingCharacterScoresZero()
      {
         Assert.AreEqual(0, FuzzyMatcher.Score("xyz", "NavigationView"));
         Assert.AreEqual(0, FuzzyMatcher.Score("vn", "nv"));
      }
      [TestMethod]
      public void MatchIsCaseInsensitive()
      {
         Assert.AreEqual(FuzzyMatcher.Score("NAV", "navigation"), FuzzyMatcher.Score("nav", "NAVIGATION"));
         Assert.IsTrue(FuzzyMatcher.Score("nav", "Navigation") > 0);
      }
      [TestMethod]
      public void WordStartScoresHigherThanMidWord()
      {
         Assert.IsTrue(FuzzyMatcher.Score("b", "open bar") > FuzzyMatcher.Score("b", "open ebar"));
      }
      [TestMethod]
      public void ConsecutiveMatchesScoreHigherThanSpreadMatches()
      {
         Assert.IsTrue(FuzzyMatcher.Score("ab", "xxab") > FuzzyMatcher.Score("ab", "xaxb"));
      }
      [TestMethod]
      public void ExactScoreFollowsTheFormula()
      {
         // 'n' at word start: 10 + 20; 'v' after one skipped character: 10; one skipped character: -1.
         Assert.AreEqual(39, FuzzyMatcher.Score("nv", "NavigationView"));
      }
      [TestMethod]
      public void NavigationViewOutranksInfoBarForNv()
      {
         int navigation = FuzzyMatcher.Score("nv", "NavigationView");
         int info = FuzzyMatcher.Score("nv", "InfoBar Severity Overview");
         Assert.IsTrue(navigation > info, navigation + " vs " + info);
         Assert.IsTrue(info > 0);
      }
   }
}
