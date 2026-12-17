using System.Text;
using System.Text.Json;

Console.OutputEncoding = Encoding.UTF8;
var path = args.Length == 0 ? Path.Combine(AppContext.BaseDirectory, "numbers.json") : args[0];

try
{
    var numbers = JsonSerializer.Deserialize<int[]>(File.ReadAllText(path))
        ?? throw new JsonException("Очікується масив цілих чисел.");

    Console.WriteLine($"Унікальних значень: {NumberAnalysis.CountDistinct(numbers)}");
    Console.WriteLine($"Найдовша зростаюча послідовність: {NumberAnalysis.LongestIncreasing(numbers)}");
    Console.WriteLine($"Найдовша послідовність додатних чисел: {NumberAnalysis.LongestPositive(numbers)}");
    return 0;
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
{
    Console.Error.WriteLine($"Не вдалося прочитати числа з файлу «{path}». {error.Message}");
    return 1;
}
