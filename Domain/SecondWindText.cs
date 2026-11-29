using System.Globalization;

namespace CharmCoffeeCup.Domain
{
	/// <summary>The sentence the player reads while holding the valuable, built from the settings in force.</summary>
	internal static class SecondWindText
	{
		internal static string Describe(float restorePercent)
		{
			return $"When your energy runs out, {Number(restorePercent)}% of it comes back.";
		}

		private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
	}
}
