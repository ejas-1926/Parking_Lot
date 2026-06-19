using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Models
{
    internal class FloorModel
    {
        List<ParkingLotModel> MediumSpot;
        List<ParkingLotModel> SmallSpot;
        List<ParkingLotModel> LargeSpot;
        int FloorNumber { get; set; }
    }
}
