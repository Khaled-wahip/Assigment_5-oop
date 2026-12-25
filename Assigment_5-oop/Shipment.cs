using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_5_oop
{
   
    internal partial class Shipment
    {
        public string TrackingCode { get; set; }

        public string Description { get; set; }
        public decimal Weight { get; set; }


        public decimal Deliveryfee { get; set; }
        public static int TotaleShipmentCreated = 0;


        // public  decimal EstimatedCost { get; }

        //public decimal EstimatedCost
        //{
        //    get
        //    {


        //        return estimatedCost = deliveryfee + (weight * 5);

        //    }

        //    set { estimatedCost = value; }
        //}
        public DeliveryAddress Destination;


        //public Shipment(string trackingCode)
        //{
        //    TrackingCode = trackingCode;
        //    description = "Unknown";
        //    weight = 10;
        //    deliveryfee = 50;
        //    Destination = new DeliveryAddress("khaled", "Main Street", 123);


        //}
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            Deliveryfee = deliveryfee;
            Destination = destination;
            TotaleShipmentCreated++;
        }
        #region Static Mathods
        public static int GetTotaleShipmentCreated()
        {
            TotaleShipmentCreated++;
            return TotaleShipmentCreated;
        }
        #endregion
        #region Static Constractor
        static Shipment()
        {
            TotaleShipmentCreated++;
            Console.WriteLine("Shipment System Initialzed");
            Console.WriteLine();
            Console.WriteLine("===============================================");
        }
        #endregion


        //Methods
        //public Shipment CopyShipment()
        //{
        //    return new Shipment
        //    {
        //    };
        //}

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }
        public Shipment DeepCopy()
        {
            Shipment shipment = (Shipment)MemberwiseClone();
            shipment.Destination = new DeliveryAddress(Destination.City);
            return shipment;
        }

        //public Shipment CopyShipment()
        //{

        //}
        //public Shipment CopyShipment()
        //{
        //    return new Shipment
        //    {
        //        TrackingCode = this.TrackingCode,
        //        Description = this.Description,
        //        Weight = this.Weight,
        //        Deliveryfee = this.Deliveryfee,
        //        Destination = this.Destination,
        // DeliveryAddress=this.Destination

        public partial void OnTrackingStatusChanged(string newStatus);

        //  public  void DisplayShipmentDetails();
    }
}




