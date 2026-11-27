using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Types
{
    public class SemaphoreLearn
    {
        public static void RepetitionRelease()
        {
            var semaphore = new Semaphore(1, 1);
            try
            {
                semaphore.WaitOne();
                semaphore.Release();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetType().FullName);
            }
        }
    }
}
