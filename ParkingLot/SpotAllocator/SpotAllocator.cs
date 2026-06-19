using ParkingLot.Interfaces;
using ParkingLot.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.SpotAllocator
{
    internal class SpotAllocator : ISpotAllocator
    {




        List<ParkingLotModel> MediumSpot;
        List<ParkingLotModel> SmallSpot;
        List<ParkingLotModel> LargeSpot;
        public void AllocateSpot(int id)
        {
          
        }

        public ParkingLotModel getSpot()
        {
            throw new NotImplementedException();
        }

        public SpotAllocator()
        {
            MediumSpot = new();
            SmallSpot = new();
            LargeSpot = new();
        }

        public void UnAllocateSpot(int id)
        {
            throw new NotImplementedException();
        }
    }
}
