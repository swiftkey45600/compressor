using ArchiverApp;
string input = Console.ReadLine() ?? "";

string compressed = Archiver.CompressString(input);
Console.WriteLine(compressed);

string decompressed = Archiver.DecompressString(compressed);
Console.WriteLine(decompressed);