    static string LatinLetter(char c)
    {
        int index = Alphabet.Cyrillic.IndexOf(char.ToLower(c));
        if (index < 0)
            return c.ToString();
        string latin = Alphabet.Latin[index];
        if (char.IsUpper(c) && latin.Length > 0)
            return char.ToUpper(latin[0]) + latin.Substring(1);
        return latin;
    }

    static string ToLatin(string text)
    {
        string result = "";
        foreach (char c in text)
            result += LatinLetter(c);
        return result;
    }

    static bool SameInLatin(string fullName1, string fullName2)
    {
        string surname1 = fullName1.Split(' ')[0];
        string surname2 = fullName2.Split(' ')[0];
        return surname1 != surname2 && ToLatin(surname1) == ToLatin(surname2);
    }

    static void PrintSameInLatin(string[] names)
    {
        for (int i = 0; i < names.Length; i++)
        {
            for (int j = i + 1; j < names.Length; j++)
            {
                if (SameInLatin(names[i], names[j]))
                    Console.WriteLine($"{names[i]} и {names[j]}: {ToLatin(names[i].Split(' ')[0])}");
            }
        }
    }
