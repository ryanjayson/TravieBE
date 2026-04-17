public static class LexoRankSort
{
    private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyz";
    private const char MinChar = '0';
    private const char MaxChar = 'z';

    public static string GetBetween(string prev, string next)
    {
        // Handle boundary cases (Top of list or Bottom of list)
        prev ??= MinChar.ToString();
        next ??= MaxChar.ToString();

        int pLen = prev.Length;
        int nLen = next.Length;
        int maxLen = Math.Max(pLen, nLen) + 1; // Add buffer for precision

        string result = "";

        for (int i = 0; i < maxLen; i++)
        {
            char p = i < pLen ? prev[i] : MinChar;
            char n = i < nLen ? next[i] : MaxChar;

            if (p == n)
            {
                result += p;
                continue;
            }

            // Find midpoint between the two characters
            int pIndex = Alphabet.IndexOf(p);
            int nIndex = Alphabet.IndexOf(n);
            int midIndex = (pIndex + nIndex) / 2;

            result += Alphabet[midIndex];

            // If we've found a distinct character between them, we're done
            if (midIndex > pIndex) break;
        }

        return result;
    }
}