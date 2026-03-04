using System;
using System.Threading;
using System.Threading.Tasks;

class DelayVsSleep
{
    // 测试 await Task.Delay（非阻塞）
    static async Task TestTaskDelay()
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 开始执行 TestTaskDelay");

        // 这里的await不会阻塞线程，线程会回到调用方继续执行
        var delayTask = Task.Delay(1000);
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Task.Delay已启动，线程未阻塞，可执行其他逻辑");

        // 等待延迟完成（此时如果线程空闲，可能会被调度去做其他事）
        await delayTask;

        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] TestTaskDelay 执行完成");
    }

    // 测试 Thread.Sleep（阻塞）
    static void TestThreadSleep()
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 开始执行 TestThreadSleep");

        // 线程被强制挂起1秒，期间什么都做不了
        Thread.Sleep(1000);

        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] TestThreadSleep 执行完成");
    }

    static async Task Main()
    {
        Console.WriteLine("=== 测试 await Task.Delay ===");
        // 启动异步方法，主线程不会被阻塞
        var delayTask = TestTaskDelay();
        // 主线程可以立即执行其他代码
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 主线程在 TestTaskDelay 等待期间继续工作");
        await delayTask;

        Console.WriteLine("\n=== 测试 Thread.Sleep ===");
        // 调用Sleep会阻塞主线程，下面的输出要等1秒后才会出现
        TestThreadSleep();
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 主线程在 TestThreadSleep 后恢复工作");
    }
}