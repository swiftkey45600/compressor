using System.Linq.Expressions;
using System.Text;

namespace ArchiverApp;

public static class Archiver
{


    /// <summary>
    /// Должна сжимать строку методом RLE.
    /// Текущая реализация не удовлетворяет всем тестам
    /// Также требуется использовать метод WriteRun для записи в outputLine и заменить тип string на StringBuilder.
    /// Пример: "aaabb" → "3a2b"
    /// Пример: "aabccc"   → "2ab3c"
    /// </summary>

    public static string CompressString(string inputLine)
    {
        char? lastC = null;
        int curCnt = 0;
        StringBuilder outputLine = new StringBuilder();
        foreach (char c in inputLine)
        {
            if (lastC == null)
            {
                lastC = c;
                curCnt = 1;
                continue;
            }
            if (c != lastC)
            {
                WriteRun(outputLine, (char)lastC, curCnt);
                curCnt = 1;
                lastC = c;
                continue;
            }
            curCnt += 1;
        }
        if (lastC != null)
            WriteRun(outputLine, (char)lastC, curCnt);
        return outputLine.ToString();
    }

    /// <summary>
    /// Заглушка: должна разжимать строку, сжатую методом RLE.
    /// Пример: "3a2b" → "aaabb"
    /// Пример: "2ab3c"   → "aabccc"
    /// Важно: при экранирова
    /// </summary>
    public static string DecompressString(string compressed)
    {
        StringBuilder outputLine = new StringBuilder();
        int cnt = 0;
        while (cnt < compressed.Length)
        {
            char symbol = compressed[cnt];
            if (Char.IsDigit(symbol))
            {
                int start = cnt;
                while (cnt < compressed.Length && Char.IsDigit(compressed[cnt]))
                {
                    cnt++;
                }
                int count = int.Parse(compressed.Substring(start, cnt - start));
                char nextSymb = compressed[cnt];
                if (nextSymb == '\\')
                {
                    char nextnextSymb = compressed[cnt + 1];
                    for (int i = 0; i < count; i++)
                    {
                        outputLine.Append(nextnextSymb);
                    }
                    cnt += 2;
                    continue;
                }
                else
                {
                    for (int i = 0; i < count; i++)
                    {
                        outputLine.Append(nextSymb);
                    }
                    cnt += 1;
                    continue;
                }
            }
            if (symbol == '\\')
            {
                char nextSymb = compressed[cnt + 1];
                outputLine.Append(nextSymb);
                cnt += 2;
                continue;
            }
            outputLine.Append(symbol);
            cnt += 1;
        } 
        return outputLine.ToString();
    }

    /// <summary>
    /// Заглушка: должна записывать (count, symbol) в выходной буфер.
    /// Пример: count=3, symbol='a' → "3a"
    /// Пример: count=1, symbol='b' → "b"
    /// </summary>
    public static void WriteRun(StringBuilder output, char symbol, int count)
    {
        if (count > 1)
            output.Append(count);
        if (Char.IsDigit(symbol) || symbol == '\\') {
            output.Append('\\');
        }
        output.Append(symbol);
    }
}

