using System;
using System.Collections.Generic;
using System.Text;

namespace Raynegard_Asset_Extractor
{
    public class RG_ProgressTracker
    {
        public static void ProgressUpdate(int current, int total, string name)
        {
            double percent = (double)current / total * 100;
            Console.Write($"\rProgress on {name}: {current}/{total} ({percent:F1}%)   ");

            if (current == total)
            {
                Console.WriteLine();
                Console.WriteLine();
            }
                    
                //Console.WriteLine($"{name}: Completed"); // finish the line
        }
    }
}
