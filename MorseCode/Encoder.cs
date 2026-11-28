using System.Text;

namespace MorseCode;

public class Encoder(char invalidChar = '?')
{
    public char InvalidChar { get; } = invalidChar;

    /// <summary>
    /// Encodes the message to Morse code using the MorseCodeArray defined in the Code class.
    /// Invalid characters are replaced with a question mark ("?").
    /// </summary>
    public string EncodeToMorseCode(string message)
    {
        string result = "";
        string upperMessage = string.Join(
            ' ',
            message
                .Trim()
                .ToUpperOrdinal()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries));
        
        for (int i = 0; i < upperMessage.Length; i++)
        {
            char charactor = upperMessage[i];
            result += Code.MorseCodeArray
                .FirstOrDefault(c => c.charactor == charactor, (charactor: InvalidChar, code: $"{InvalidChar}"))
                .code;
            try { result += result[^1] == '/' || upperMessage[i + 1] == ' ' ? "" : " "; }
            catch (IndexOutOfRangeException) { }
        }

        return result;
    }
}
