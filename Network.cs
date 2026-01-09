using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace mt
{
   internal class Network
   {
      private readonly double area_length_km;
      private readonly double area_width_km;
      private readonly double area_km2;
      protected uint N_total;             //  Общ брой абонати
      List<Base_Station> stations = new List< Base_Station >();

      GSM gsm;

      public Network( double area_length_km, double area_width_km, uint N_total, GSM.Version gsm_tech )
      {
         this.area_length_km = area_length_km;
         this.area_width_km  = area_width_km;
         area_km2            = area_length_km * area_width_km;
         this.N_total        = N_total;


         switch( gsm_tech )
         {
            case GSM.Version.gsm_1:
               gsm = new G1();
               break;

            case GSM.Version.gsm_2:
               gsm = new G2();
               break;

            case GSM.Version.gsm_3:
               gsm = new G3();
               break;

            default:
            case GSM.Version.gsm_4:
               gsm = new G4();
               break;

            case GSM.Version.gsm_5:
               gsm = new G5();
               break;
         }


         // Compute number of base stations - КОРИГИРАЙ
         uint BW = 20000000; //  Обща честотна лента
         double n = 0.75; //  Overhead factor(0.7 - 0.8)
         double N_sectors = 3;

         double N_coverage = area_km2 / (2.6 * gsm.r_cell * gsm.r_cell);
         double C_cell = (BW / gsm.n_reuse) * gsm.se_spectral_efficiency * n; //  # в Mbps

         double Throughput_per_user = 0.33;
         double Users_per_cell = C_cell / Throughput_per_user;
         double N_capacity = N_total / Users_per_cell;

         double N_cells = Math.Max( N_coverage, N_capacity );
         double N_BS = N_cells / N_sectors;


         //C_cell = (BW / gsm.n_reuse) * gsm.se_spectral_efficiency * n;
         //N_BS = max(A / (2.6 × R²), N_total / C_cell) / N_sectors
         //N_BS = max(A / (2.6 × R²), (N_total × N_reuse)/ (BW × gsm.se_spectral_efficiency* n)) / N_sectors
         //uint N_BS = Math.Ceiling( Math.Max( area_km2 / (2.6 * gsm.r_cell * gsm.r_cell), N_total / gsm.c_cell) * (gsm.n_reuse / gsm.n_sectors ) );

         double radius = Math.Sqrt( area_km2 / (Math.PI * N_BS) );
         double bs_x = radius / 2;
         double bs_y = radius / 2;


         // Create and distributer the base stations
         for( uint i = 0; i < N_BS; i++ )
         {
            stations.Add( new Base_Station( gsm, new PointD( bs_x, bs_y ), i + 1 ) );

            bs_x += radius;

            if( bs_x > area_width_km )
            {
               bs_x  = radius / 2;
               bs_y += radius;
            }
         }
         

         // Connect the base stations
         foreach( Base_Station bs in stations )
         {
            bs.Connect_to_peers( stations );
         }
      }
   }
}
