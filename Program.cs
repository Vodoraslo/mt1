using mt;
using System;


namespace YourNamespace
{
   class Program
   {



      static void Main(string[] args)
      {
         Network network = new Network( 10, 10, 20000, GSM.Version.gsm_3 );

         Console.WriteLine("Hello World!");
      }




      private static readonly uint F_carrier = 5000;
      private static readonly double A_carrier = 1.0;

      private static readonly uint F_message = 500;
      private static readonly double A_message = 0.5;


      void Code_decode_data_sample()
      {
         Modulator m = new Amplitude_Modulator( F_carrier, A_carrier, A_message );

         double t_duration_sec = 0.01;

         double[] raw_message = new double[(uint)(m.Sampling_rate * t_duration_sec) +1];
         double[] time = new double[raw_message.Length];

         for ( int i = 0; i < raw_message.Length; i++ )
         {
            time[i] = i * m.Delta_t;
            raw_message[i] = A_message * Math.Sin( 2 * Math.PI * F_message * time[i] );
         }

         double[] modulated_data = m.Modulate( A_message, raw_message);

         Debugger.SaveRawAndModulated( time, raw_message, modulated_data, "C:\\Users\\Miroslav\\Desktop\\Mobile_technologies\\Project\\mt\\raw_modulated.csv" );
         
         double[] demodulated = m.Demodulate( modulated_data, 2 * F_message, 101, Modulator.Wave_offset.Positive );

         double[] time_demodulated = new double[demodulated.Length];

         for (int i = 0; i < demodulated.Length; i++)
         {
            time_demodulated[i] = i * m.Delta_t;
         }


         Debugger.SaveRawAndModulated( time_demodulated, demodulated, demodulated, "C:\\Users\\Miroslav\\Desktop\\Mobile_technologies\\Project\\mt\\de_modulated.csv");
      }
   }
}