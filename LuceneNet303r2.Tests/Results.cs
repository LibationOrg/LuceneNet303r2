using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LuceneNet303r2Tests
{
	public class SearchResults
	{
		public int QtyHits { get; }
		public List<ResultHit> Hits { get; }

		public SearchResults(int qtyHits, List<ResultHit> hits)
		{
			QtyHits = qtyHits;
			Hits = hits;
		}
	}

	public class ResultHit
	{
		public float Score { get; }

		public List<(string name, string value)> HitFields { get; }

		public ResultHit(float score, List<(string name, string value)> hitFields)
		{
			Score = score;
			HitFields = hitFields;
		}
	}

	public static class ResultsCompare
	{
		public static void AssertEquiv(this SearchResults expected, SearchResults actual)
		{
			Assert.AreEqual(expected.QtyHits, actual.QtyHits);
			Assert.HasCount(expected.Hits.Count, actual.Hits);

			for (var i = 0; i < actual.Hits.Count; i++)
			{
				Assert.AreEqual(expected.Hits[i].Score, actual.Hits[i].Score);
				Assert.AreSequenceEqual(expected.Hits[i].HitFields, actual.Hits[i].HitFields, EqualityComparer<(string name, string value)>.Create((a,b) => a.name == b.name && a.value == b.value));
			}
		}
	}
}
