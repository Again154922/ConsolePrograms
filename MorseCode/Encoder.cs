using System.Text;

namespace MorseCode;

public class Encoder(string message)
{
    public string Message { get; } = message.Trim().ToUpperOrdinal();

    public string EncodeToMorseCode()
    {
        string result = "";
        
        foreach (var charactor in Message)
        {
            result += Code.MorseCodeArray
                .FirstOrDefault(c => c.charactor == charactor, (charactor: '?', code: "?"))
                .code;
        }

        return result;
    }
}