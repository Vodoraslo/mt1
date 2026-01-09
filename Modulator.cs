using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace mt
{
   public abstract class Modulator
   {
      protected readonly double delta_t;
      protected readonly uint   sampling_rate;

      public abstract double[] Modulate( double Am, double[] data );
      public abstract double[] Demodulate( double[] modulated_message, double cutoff_Frequency, int filter_Length, Wave_offset wave_offset );

      public double Delta_t { get { return delta_t; } }
      public uint Sampling_rate { get { return sampling_rate; } }

      protected Modulator( uint sampling_rate )
      {
         this.sampling_rate = sampling_rate;

         delta_t = 1 / (double)sampling_rate;
      }

      public enum Wave_offset
      {
         Positive,
         Balanced
      }
   }

   public class Amplitude_Modulator : Modulator
   {
      private readonly ulong  Frequency_carrier_Hz;
      private readonly double Amplitude_carrier_mV;

      private readonly double A_message_mV;

      public Amplitude_Modulator( ulong Frequency_carrier_Hz, double Amplitude_carrier_mV, double A_message_mV )
         : base( 44100 )
      {
         this.Frequency_carrier_Hz = Frequency_carrier_Hz;
         this.Amplitude_carrier_mV = Amplitude_carrier_mV;

         this.A_message_mV = A_message_mV;
      }
      public override double[] Modulate( double A_message_mV, double[] message )
      {
         // Modulation index
         // mu = Am / Ac;   % should be <= 1 for standard AM
         double mu = A_message_mV / Amplitude_carrier_mV;

         // % AM signal(DSB - LC: Double Sideband, Large Carrier)
         // s = (1 + mu * sin(2 * pi * fm * t)).* c;
         double[] modulated = new double[message.Length];

         for( uint index = 0; index < message.Length; index++ )
         {
            double c = Amplitude_carrier_mV * Math.Cos( 2 * Math.PI * Frequency_carrier_Hz * (index * delta_t) );

            modulated[index] = (1 + mu * message[index]) * c;
         }
         
         return modulated;
      }
      public override double[] Demodulate( double[] modulated_message, double cutoff_Frequency, int filter_Length, Wave_offset wave_offset )
      {
         double[] envelope = new double[modulated_message.Length];

         for( uint i = 0; i < modulated_message.Length; i++ )
         {
            envelope[i] = Math.Abs( modulated_message[i] );
         }


         // 2) Low-pass filter to remove carrier ripple
         Filter f1 = new Filter( filter_Length, cutoff_Frequency, Sampling_rate );

         double[] filtered = f1.FiltFilt( envelope );


         // 3) Remove DC offset
         double max = filtered[0];

         // Find the first max
         uint index = 1;
         for( ; index < filtered.Length; index++ )
         {
            if( filtered[index] > max )
            {
               max = filtered[index];

               continue;
            }

            break;
         }

         double min = max;
         // Find the first min after the first max
         for( ; index < filtered.Length; index++ )
         {
            if( filtered[index] < min)
            {
               min = filtered[index];

               continue;
            }

            break;
         }


         double wave_heigth  = max - min;
         double search_value = 0;

         switch( wave_offset )
         {
            case Wave_offset.Positive:
               for( int i = 0; i < filtered.Length; i++ )
               {
                  filtered[i] -= min;
               }
               search_value = wave_heigth / 2;
               break;

            case Wave_offset.Balanced:
               for( int i = 0; i < filtered.Length; i++ )
               {
                  filtered[i] -= (wave_heigth / 2 + Math.Abs( min ));
               }
               search_value = 0;
               break;
         }


         int first_index = -1;
         for (int i = 0; i < filtered.Length && -1 == first_index; i++)
         {
            if( search_value < filtered[i] )
            {
               first_index = i;
            }
         }

         int last_index = -1;
         for( int i = filtered.Length - 1; -1 < i && -1 == last_index; i-- )
         {
            if( search_value < filtered[i] )
            {
               last_index = i;
            }
         }

         double[] shifted = new double[last_index - first_index];

         for( int i = 0; i < shifted.Length; i++)
         {
            shifted[i] = filtered[i + first_index];
         }

         return shifted;
      }
   }

   public class Frequecy_Modulator : Modulator
   {
      public Frequecy_Modulator()
       : base( 44100 )
      {

      }

      public override double[] Modulate( double Am, double[] data )
      {
         return new double[0];
      }
      public override double[] Demodulate( double[] modulated_message, double cutoff_Frequency, int filter_Length, Wave_offset wave_offset)
      {
         return new double[0];
      }
   }
}
