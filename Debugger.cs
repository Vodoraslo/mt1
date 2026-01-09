using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mt
{
   internal class Debugger
   {
      public static void SaveRawAndModulated( double[] time, double[] raw, double[] modulated, string filename )
      {
         using (StreamWriter sw = new StreamWriter(filename))
         {
            sw.WriteLine("time,raw,modulated");

            for (int i = 0; i < time.Length; i++)
            {
               sw.WriteLine($"{time[i]:F6},{raw[i]:F6},{modulated[i]:F6}");
            }
         }
         Console.WriteLine($"Saved to {filename}");
      }

      public static void SaveModulatedAndDemodulated(double[] time, double[] modulated, double[] demodulated, string filename = "mod_demod.csv")
      {
         using (StreamWriter sw = new StreamWriter(filename))
         {
            sw.WriteLine("time,modulated,demodulated");
            for (int i = 0; i < time.Length; i++)
            {
               sw.WriteLine($"{time[i]:F6},{modulated[i]:F6},{demodulated[i]:F6}");
            }
         }
         Console.WriteLine($"Saved to {filename}");
      }

      public static void SaveAllSignals(double[] time, double[] raw, double[] modulated, double[] demodulated, string filename = "all_signals.csv")
      {
         using (StreamWriter sw = new StreamWriter(filename))
         {
            sw.WriteLine("time,raw,modulated,demodulated");
            for (int i = 0; i < time.Length; i++)
            {
               sw.WriteLine($"{time[i]:F6},{raw[i]:F6},{modulated[i]:F6},{demodulated[i]:F6}");
            }
         }
         Console.WriteLine($"Saved to {filename}");
      }

      public static void SaveArray( double[] array_to_save, string filename )
      {
         using (StreamWriter sw = new StreamWriter(filename))
         {
            for (int i = 0; i < array_to_save.Length; i++)
            {
               sw.WriteLine($"{array_to_save[i]:F6}");
            }
         }
         Console.WriteLine($"Saved to {filename}");
      }
   }
}
