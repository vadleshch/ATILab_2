using System;
using System.IO;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Оберіть дію: 1 - Закодувати, 2 - Декодувати");
string choice = Console.ReadLine();
Console.WriteLine("Уведіть назву файла:");
string fileName = Console.ReadLine();
if (!File.Exists(fileName))
{
    Console.WriteLine("Файл не знайдено!");
    return;
}
if (choice == "1")
{
    string outputFileName = fileName + ".rle";
    byte[] fileBytes = File.ReadAllBytes(fileName);
    byte[] encodedBytes = Coder(fileBytes);
    File.WriteAllBytes(outputFileName, encodedBytes);
    Console.WriteLine($"Файл успішно закодовано: {outputFileName}");
}
else if (choice == "2")
{
    string outputFileName = fileName.EndsWith(".rle") ? fileName.Replace(".rle", "") : "decoded_" + fileName;
    byte[] fileBytes = File.ReadAllBytes(fileName);
    byte[] decodedBytes = Decoder(fileBytes);
    File.WriteAllBytes(outputFileName, decodedBytes);
    Console.WriteLine($"Файл успішно декодовано: {outputFileName}");
}

byte[] Coder(byte[] bytes)
{
    List<byte> result = new List<byte>();
    int i = 0;
    while (i < bytes.Length)
    {
        int runLength = 1;
        while (i + runLength < bytes.Length && bytes[i] == bytes[i + runLength] && runLength < 129)
        {
            runLength++;
        }
        if (runLength >= 2)
        {
            result.Add((byte)(128 + runLength - 2));
            result.Add(bytes[i]);
            i += runLength;
        }
        else
        {
            int literalLength = 0;
            while (i + literalLength < bytes.Length && literalLength < 128)
            {
                if (i + literalLength + 2 < bytes.Length &&
                    bytes[i + literalLength] == bytes[i + literalLength + 1] &&
                    bytes[i + literalLength] == bytes[i + literalLength + 2])
                {
                    break;
                }
                literalLength++;
            }
            if (literalLength > 0)
            {
                result.Add((byte)(literalLength - 1));
                for (int k = 0; k < literalLength; k++)
                {
                    result.Add(bytes[i + k]);
                }
                i += literalLength;
            }
        }
    }
    return result.ToArray();
}

byte[] Decoder(byte[] bytes)
{
    List<byte> result = new List<byte>();
    int i = 0;
    while (i < bytes.Length)
    {
        byte L = bytes[i];
        if ((L & 0x80) > 0)
        {
            int runLength = (L & 0x7F) + 2;
            byte value = bytes[i + 1];
            for (int j = 0; j < runLength; j++)
            {
                result.Add(value);
            }
            i += 2;
        }
        else
        {
            int literalLength = (L & 0x7F) + 1;
            for (int j = 0; j < literalLength; j++)
            {
                result.Add(bytes[i + 1 + j]);
            }
            i += (1 + literalLength);
        }
    }
    return result.ToArray();
}
