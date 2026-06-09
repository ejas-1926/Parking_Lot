using ParkingLot.Interfaces;
using ParkingLot.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Classes
{
    internal class ParkingSystem : IParkingSystem
    {
        ISpotAllocator spotallocator;
        ITicketGenerator ticketGenerator;
        IPriceCalculator priceCalculator;
        
        public ParkingSystem() { 
        
        
        
        }

        public void getTicketFare(ParkingLotModel parkinglot)
        {
            priceCalculator.getTicketFare(parkinglot);
            
        }

        public ParkingLotModel ParkVehicle()
        {
           var spot =  spotallocator.getSpot();
            if(spot!=null)
           spotallocator.AllocateSpot(spot.Id);
            return spot;
        }

        public void printTicket(ParkingLotModel model)
        {
            ticketGenerator.printTicket(model);
        }

        public bool UnParkVehicle(ParkingLotModel parkinglot)
        {
            spotallocator.UnAllocateSpot(parkinglot.Id);
            return true;
        }
    }
}
