using ParkingLot.Models;


namespace ParkingLot.Interfaces
{
    internal interface ISpotAllocator
    {

        //interface that returns the praking lot based on conditions
        ParkingLotModel getSpot();
    }


    internal interface ITicketGenerator
    {


        void printTicket(ParkingLotModel parkingLot);
    }


    internal interface IPriceCalculator
    {
        double getTicketFare(ParkingLotModel model);
    }



}


