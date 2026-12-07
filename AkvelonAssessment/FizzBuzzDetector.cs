using System.Text;

namespace AkvelonAssessment;

/// <summary>
/// Provides functionality to detect and replace every third and fifth word
/// in a text with "Fizz", "Buzz", or "FizzBuzz".
/// </summary>
public sealed class FizzBuzzDetector
{
    /// <summary>
    /// Determines whether the specified character is an ASCII alphanumeric character or an apostrophe.
    /// </summary>
    /// <param name="c">The character to evaluate.</param>
    /// <returns><c>true</c> if the character is a valid word character; otherwise, <c>false</c>.</returns>
    private static bool IsWordChar(char c)
    {
        return (c >= 'a' && c <= 'z') ||
               (c >= 'A' && c <= 'Z') ||
               (c >= '0' && c <= '9') ||
               c == '\'';
    }
    /// <summary>
    /// Replaces every third alphanumeric word with "Fizz", every fifth with "Buzz",
    /// and every fifteenth with "FizzBuzz", while keeping all whitespaces and symbols intact.
    /// </summary>
    /// <param name="inputString">The input text to process. Must not be null and its length must be between 7 and 100.</param>
    /// <returns>
    /// A <see cref="Result"/> instance containing the modified string and the total count of replacements.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inputString"/> is null.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when the length of <paramref name="inputString"/> is less than 7 or greater than 100.
    /// </exception>
    public Result GetOverlappings(string inputString)
    {
        if (inputString == null)
        {
            throw new ArgumentNullException(nameof(inputString));
        }
        if(inputString.Length < 7 || inputString.Length > 100)
        {
            throw new ArgumentException(nameof(inputString));
        }
        int word = 1;
        int i = 0;
        int count = 0;
        StringBuilder output = new();
        while(i < inputString.Length)
        {
            if(!IsWordChar(inputString[i]))
            {
                output.Append(inputString[i]);
                i++;
                continue;
            }
            StringBuilder currentWord = new();
            while (i < inputString.Length && IsWordChar(inputString[i]))
            {
                currentWord.Append(inputString[i]);
                i++;
            }
            if (word % 3 == 0 && word % 5 == 0)
            {
                output.Append("FizzBuzz");
                count++;
            }
            else if (word % 3 == 0)
            {
                output.Append("Fizz");
                count++;
            }
            else if (word % 5 == 0)
            {
                output.Append("Buzz");
                count++;
            }
            else
            {
                output.Append(currentWord.ToString());
            }
            word++;
        }
        return new Result
        {
            Count = count,
            OutputString = output.ToString()
        };
    }
}
/// <summary>
/// Represents the output result of the <see cref="FizzBuzzDetector.GetOverlappings"/> method.
/// </summary>
public sealed class Result
{
    /// <summary>
    /// Gets or sets the total number of "Fizz", "Buzz", and "FizzBuzz" occurrences in the output string.
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// Gets or sets the transformed string with target words replaced.
    /// </summary>
    public string OutputString { get; set; } = string.Empty;

    /// <summary>
    /// Returns a string representation of the result containing the count and output string.
    /// </summary>
    /// <returns>A formatted string displaying <see cref="Count"/> and <see cref="OutputString"/>.</returns>
    public override string ToString()
    {
        return $"Count: {Count}, OutputString: {OutputString}";
    }
}