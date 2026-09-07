namespace TextHelpers;

using System.Collections.Generic;
using System.Linq;

public static class TextHelpers
{
	/// <summary>
	/// Determines whether the string is a palindrome. 
	/// </summary>
	/// <remarks>
	/// The string must contain at least 3 letters to be considered a palindrome. The check is case-insensitive and ignores non-letter characters.
	/// </remarks>
	/// <param name="text">The string to check.</param>
	/// <returns>true if the string is a palindrome; otherwise, false.</returns>
	public static bool IsPalindrome( this string text )
	{
		IEnumerable<char> chars = text.ToCharArray().Where( char.IsLetter ).Select( char.ToLower );
		return chars.Count() >= 3 && chars.SequenceEqual( chars.Reverse() );
	}
}
