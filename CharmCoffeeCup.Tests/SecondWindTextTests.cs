using CharmCoffeeCup.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmCoffeeCup.Tests
{
	[TestClass]
	public class SecondWindTextTests
	{
		[TestMethod]
		public void Describe_SaysWhatThePowerDoes()
		{
			Assert.AreEqual(
				"When your energy runs out, 30% of it comes back.",
				SecondWindText.Describe(30f));
		}
	}
}
