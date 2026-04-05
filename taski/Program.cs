using System;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        await GreetAsync("Іван");

        int sum = await AddAsync(5, 7);
        Console.WriteLine("Сума: " + sum);

        var sw1 = Stopwatch.StartNew();

        var user = await LoadUserAsync();
        var orders = await LoadOrdersAsync();
        var settings = await LoadSettingsAsync();

        sw1.Stop();
        Console.WriteLine($"Послідовно: {sw1.ElapsedMilliseconds} мс");

        var sw2 = Stopwatch.StartNew();

        var t1 = LoadUserAsync();
        var t2 = LoadOrdersAsync();
        var t3 = LoadSettingsAsync();

        await Task.WhenAll(t1, t2, t3);

        sw2.Stop();
        Console.WriteLine($"Паралельно: {sw2.ElapsedMilliseconds} мс");

        var s1 = ServerAsync("Server1", 3000);
        var s2 = ServerAsync("Server2", 1000);
        var s3 = ServerAsync("Server3", 2000);

        var first = await Task.WhenAny(s1, s2, s3);
        Console.WriteLine("Перший відповів: " + first.Result);

        var slowTask = SlowOperationAsync();
        var timeoutTask = Task.Delay(2000);

        var result = await Task.WhenAny(slowTask, timeoutTask);

        if (result == slowTask)
            Console.WriteLine("Встигли!");
        else
            Console.WriteLine("Таймаут!");
    }

    // 1
    static async Task GreetAsync(string name)
    {
        await Task.Delay(1000);
        Console.WriteLine($"Привіт, {name}!");
    }

    // 2
    static async Task<int> AddAsync(int a, int b)
    {
        await Task.Delay(500);
        return a + b;
    }

    // 3 и 4
    static async Task<string> LoadUserAsync()
    {
        await Task.Delay(1000);
        return "User";
    }

    static async Task<string> LoadOrdersAsync()
    {
        await Task.Delay(1500);
        return "Orders";
    }

    static async Task<string> LoadSettingsAsync()
    {
        await Task.Delay(2000);
        return "Settings";
    }

    // 5
    static async Task<string> ServerAsync(string name, int ms)
    {
        await Task.Delay(ms);
        return name;
    }

    // 8
    static async Task SlowOperationAsync()
    {
        await Task.Delay(5000);
    }
}