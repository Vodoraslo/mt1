using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mt
{
   internal class Filter
   {
      private readonly double[] filter_Coeffs = new double[0];

      public double[] Coeffs { get { return filter_Coeffs; } }
      public Filter( int filter_Length, double cutoff_Freq, double sample_Rate )
      {
         if( 0 == (filter_Length & 1) )
         {
            // Ensure odd length
            filter_Length++;
         }

         filter_Coeffs = new double[filter_Length];

         int M = (filter_Length - 1) / 2;
         double fc = cutoff_Freq / sample_Rate; // Normalized cutoff frequency

         for (int n = 0; n < filter_Length; n++)
         {
            int nMinusM = n - M;

            // Sinc function
            if (nMinusM == 0)
            {
               filter_Coeffs[n] = 2 * fc;
            }
            else
            {
               filter_Coeffs[n] = Math.Sin(2 * Math.PI * fc * nMinusM) / (Math.PI * nMinusM);
            }

            // Hamming window
            filter_Coeffs[n] *= 0.54 - 0.46 * Math.Cos(2 * Math.PI * n / (filter_Length - 1));
         }

         // Normalize
         double sum = filter_Coeffs.Sum();
         for (int i = 0; i < filter_Length; i++)
         {
            filter_Coeffs[i] /= sum;
         }
      }

      /// <summary>
      /// Zero-phase filtering (forward-backward filter)
      /// </summary>
      public double[] FiltFilt( double[] message_data )
      {
         // Forward filter
         double[] y1 = FIR_filter( message_data );

         // Reverse
         Array.Reverse(y1);

         // Backward filter
         double[] y2 = FIR_filter( y1 );

         // Reverse back
         Array.Reverse( y2 );

         return y2;
      }

      /// <summary>
      /// FIR filter implementation
      /// </summary>
      private double[] FIR_filter( double[] x )
      {
         int n = x.Length;
         int m = filter_Coeffs.Length;
         double[] y = new double[n];

         for( int i = 0; i < n; i++ )
         {
            y[i] = 0;
            for (int j = 0; j < m; j++)
            {
               if (i - j >= 0)
               {
                  y[i] += filter_Coeffs[j] * x[i - j];
               }
            }
         }

         return y;
      }
   }
}
