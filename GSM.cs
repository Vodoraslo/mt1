using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mt
{
   public abstract class GSM
   {
      public enum Version
      {
         gsm_1,
         gsm_2,
         gsm_3,
         gsm_4,
         gsm_5,
      }

      protected Version version;

      // R_cell = Радиус на клетка по технология(km)
      protected double R_cell = 0;

      // C_cell = Капацитет по технология(абонати)
      protected int C_cell = 0;

      // N_reuse = Честотна раздалеченост(1, 3, 4, 7...)
      protected int N_reuse = 0;

      // SE_spectral_efficiency
      protected double SE_spectral_efficiency = 1;


      public double r_cell {  get { return R_cell; } }
      public int c_cell { get { return C_cell; } }
      public int n_reuse { get { return N_reuse; } }
      public double se_spectral_efficiency { get { return SE_spectral_efficiency; } }
   }

   public class G1 : GSM
   {
      public G1()
      {
         version = Version.gsm_1;

         Random random = new Random();

         // Технология     Радиус (km)    Капацитет/клетка  Типичен Reuse	SE (bps/Hz)
         // 1G(AMPS)       2 - 20         20 - 50           7	            0.5
         R_cell    = random.Next(  2, 20 );
         C_cell    = random.Next( 20, 50 );
         N_reuse   = 7;
         SE_spectral_efficiency = 0.5;
      }
   }

   public class G2 : GSM
   {
      public G2()
      {
         version = Version.gsm_2;

         Random random = new Random();

         // Технология  Радиус (km) Капацитет/клетка  Типичен Reuse	SE (bps/Hz)
         // 2G(GSM)     1 - 35      200 - 300         3-4            1
         R_cell    = random.Next( 1, 35 );
         C_cell    = random.Next( 200, 300 );
         N_reuse   = random.Next( 3, 4 );
         SE_spectral_efficiency = 1;
      }
   }

   public class G3 : GSM
   {
      public G3()
      {
         version = Version.gsm_3;

         Random random = new Random();

         // Технология  Радиус (km) Капацитет/клетка  Типичен Reuse	SE (bps/Hz)
         // G(UMTS)     1 - 15      500 - 1000        1              1-2
         R_cell    = random.Next( 1, 15 );
         C_cell    = random.Next( 500, 1000 );
         N_reuse   = 1;
         SE_spectral_efficiency = random.Next( 1, 2 );
      }
   }
   public class G4 : GSM
   {
      public G4()
      {
         version = Version.gsm_4;

         Random random = new Random();

         // Технология  Радиус (km) Капацитет/клетка  Типичен Reuse	SE (bps/Hz)
         // 4G(LTE)     0.5 - 10    2000 - 5000       1              3-5
         R_cell    = ((double)random.Next( 1, 20 ))/2;
         C_cell    = random.Next( 2000, 5000 );
         N_reuse   = 1;
         SE_spectral_efficiency = random.Next( 3, 5 );
      }
   }
   public class G5 : GSM
   {
      public G5()
      {
         version = Version.gsm_5;

         Random random = new Random();

         // Технология  Радиус (km) Капацитет/клетка  Типичен Reuse	SE (bps/Hz)
         // 5G(NR)      0.2 - 5     10000 +           1              5-15
         R_cell    = ((double)random.Next( 1, 25 ))/5;
         C_cell    = random.Next( 10000, 100000 );
         N_reuse   = 1;
         SE_spectral_efficiency = random.Next( 5, 15 );
      }
   }
}
