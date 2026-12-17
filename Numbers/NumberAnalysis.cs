internal static class NumberAnalysis
{
    // Завдання 1. Порахуйте кількість різних цілих чисел із файлу за допомогою PLINQ.
    internal static int CountDistinct(int[] numbers) => numbers.AsParallel().Distinct().Count();

    // Завдання 2. За допомогою PLINQ знайдіть довжину найдовшої
    // неперервної строго зростаючої послідовності.
    internal static int LongestIncreasing(int[] numbers)
    {
        var starts = ParallelEnumerable.Range(1, Math.Max(0, numbers.Length - 1))
            .Where(index => numbers[index] <= numbers[index - 1])
            .OrderBy(index => index)
            .ToArray();
        return LongestBetween(starts, 0, numbers.Length, 0);
    }

    // Завдання 3. За допомогою PLINQ знайдіть довжину найдовшої
    // неперервної послідовності додатних чисел.
    internal static int LongestPositive(int[] numbers)
    {
        var stops = ParallelEnumerable.Range(0, numbers.Length)
            .Where(index => numbers[index] <= 0)
            .OrderBy(index => index)
            .ToArray();
        return LongestBetween(stops, -1, numbers.Length, 1);
    }

    private static int LongestBetween(int[] boundaries, int start, int end, int excluded)
    {
        var longest = 0;
        ParallelEnumerable.Range(0, boundaries.Length + 1).ForAll(index =>
        {
            var left = index == 0 ? start : boundaries[index - 1];
            var right = index == boundaries.Length ? end : boundaries[index];
            var length = right - left - excluded;

            var current = Volatile.Read(ref longest);
            while (length > current)
            {
                var observed = Interlocked.CompareExchange(ref longest, length, current);
                if (observed == current)
                    break;
                current = observed;
            }
        });
        return longest;
    }
}
