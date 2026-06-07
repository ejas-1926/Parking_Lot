using ParkingLot.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Models
{
    internal class ParkingLotModel
    {

        //representing id of each parking number
        int id { get; set; } 

        public VehicleSize VehicleSize { get; set; }

        bool IsFilled { get; set; }

        DateTime? LastFilled { get; set; } = null;


        //represents to which floor this is being present
        int floornumber;


    }
}
