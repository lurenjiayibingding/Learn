using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Types
{
    public class EventWaitHandleLearn
    {
        public static void CreateNamedEventHandle()
        {
            var auto = new AutoResetEvent(false);
            var manual = new ManualResetEvent(false);
            var eventWaitHandle = new EventWaitHandle(false, EventResetMode.ManualReset, "MyEvent");
            var semaphore1 = new Semaphore(1, 1, "MyEvent");
            EventWaitHandle.OpenExisting("MyEvent");


            Console.WriteLine(auto.GetType().FullName);
            Console.WriteLine(manual.GetType().FullName);
            Console.WriteLine(eventWaitHandle.GetType().FullName);

            if (auto.SafeWaitHandle.GetType() == eventWaitHandle.SafeWaitHandle.GetType())
            {
                Console.WriteLine(auto.SafeWaitHandle.GetType().FullName);
                Console.WriteLine("Types match!");
            }

            try
            {
                var auto2 = AutoResetEvent.OpenExisting("MyEvent");
                if (auto2 != null)
                {
                    //auto2.WaitOne();
                }
                else
                {

                }

                var eventWait2 = new EventWaitHandle(false, EventResetMode.AutoReset, "MyEvent", out bool createdNew);
                if (createdNew)
                {
                    Console.WriteLine("MyEvent Not Exists");
                    Console.WriteLine(eventWait2 == null);
                }
                else
                {
                    Console.WriteLine("MyEvent Already Exists");
                    Console.WriteLine(eventWait2 == null);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        public static void CreateNamedSemaphore()
        {
            try
            {
                var auto2 = Semaphore.OpenExisting("MyEvent");
                if (auto2 != null)
                {
                    //auto2.WaitOne();
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
