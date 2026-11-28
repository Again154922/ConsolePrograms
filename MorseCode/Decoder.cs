namespace MorseCode;

public class Decoder(char letterSeparator = ' ', char wordSeparator = '/')
{
    public char LetterSeparator { get; } = letterSeparator;
    public char WordSeparator { get; } = wordSeparator;
    
    public string DecodeFromMorseCode(string message)
    {
        string result = "";
        string[] words = message.Split(
            WordSeparator,
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        for (int wordIndex = 0; wordIndex < words.Length; wordIndex++)
        {
            string[] letters = words[wordIndex].Split(
                LetterSeparator,
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var letter in letters)
            {
                char charactor = Code.MorseCodeArray
                    .FirstOrDefault(c => c.code == letter, (charactor: '?', code: "?"))
                    .charactor;
                result += charactor;
            }

            if (wordIndex < words.Length - 1)
            {
                result += " ";
            }
        }

        return result;
    }
}
