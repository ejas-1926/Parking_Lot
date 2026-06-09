using ParkingLot.Models;


namespace ParkingLot.Interfaces
{
    internal interface ISpotAllocator
    {

        //interface that returns the praking lot based on conditions
        ParkingLotModel getSpot();
        void AllocateSpot(int id);

        void UnAllocateSpot(int id);

    }


    internal interface ITicketGenerator
    {


        void printTicket(ParkingLotModel parkingLot);
    }


    internal interface IPriceCalculator
    {
        double getTicketFare(ParkingLotModel model);
    }



    //FACADE INTERFACE GIVING EXPOSING MAJOR USEFUL FUNCTIONS WHILE ABSTRACTING THE COMPLEX LOGIC BEHIND
    internal interface IParkingSystem 
    {
        ParkingLotModel ParkVehicle();
        bool UnParkVehicle(ParkingLotModel parkinglot);

        void getTicketFare(ParkingLotModel parkinglot);

        void printTicket(ParkingLotModel model);


        }







}


