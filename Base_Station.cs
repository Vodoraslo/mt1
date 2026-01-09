using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mt
{
   internal class Base_Station
   {
      GSM                  gsm;
      PointD               coordinates;
      uint                 id;
      List< Phone >        phones  = new List< Phone >();
      List< Base_Station > bs_peers = new List< Base_Station >();

      public Base_Station( GSM gsm, PointD coordinates, uint id )
      {
         this.gsm = gsm;
         this.coordinates = coordinates;
         this.id = id;
      }

      public void Connect_to_peers( List< Base_Station > all_base_stations )
      {
         foreach( Base_Station bs in all_base_stations )
         {
            if( bs.id == id )
            {
               continue;
            }

            if( bs_peers.Contains( bs ) )
            {
               continue;
            }

            bs_peers.Add( bs );
         }
      }
   }
}
