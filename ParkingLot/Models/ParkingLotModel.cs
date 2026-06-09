using ParkingLot.Enums;


namespace ParkingLot.Models
{
    internal class ParkingLotModel
    {

        //representing id of each parking number
        public int Id { get; set; }
     

        public VehicleConfig VehicleConfig { get; set; }

        public bool IsFilled { get; set; }

        public DateTime? LastFilled { get; set; } = null;


        //represents to which floor this is being present
        public int FloorNumber { get; set; }


    }


   public class VehicleConfig

    {
        public VehicleSize VehicleSize { get; set; }
        public VechicleType VechicleType { get; set; }
    }
}
