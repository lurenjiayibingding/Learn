using System.Threading.Channels;

namespace CoreConsoleThread.Types
{
    public class ChannelException
    {
        private Channel<string> _channel;
        private Random _random;

        public ChannelException()
        {
            _channel = Channel.CreateUnbounded<string>();
            _random = new Random();
        }


        public async Task WriteToChannelAsync()
        {
            for (int i = 0; i < 100; i++)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Thread-{Thread.CurrentThread.ManagedThreadId}:写入: {i}");
                await _channel.Writer.WriteAsync(i.ToString());
                //await Task.Delay(1000);
                Thread.Sleep(100);
            }
        }

        public async Task WriteToChannelAsync(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Thread-{Thread.CurrentThread.ManagedThreadId}:写入:{message}");
            await _channel.Writer.WriteAsync(message);
        }


        public async Task ReadFromChannelAsync()
        {
            //while (await _channel.Reader.WaitToReadAsync())
            //{
            //    while (_channel.Reader.TryRead(out var item))
            //    {
            //        Console.ForegroundColor = ConsoleColor.Yellow;
            //        Console.WriteLine($"Thread-{Thread.CurrentThread.ManagedThreadId}: 读取: {item}");
            //    }
            //}


            await foreach (var item in _channel.Reader.ReadAllAsync())
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Thread-{Thread.CurrentThread.ManagedThreadId}: 读取: {item}");
            }
        }
    }
}
