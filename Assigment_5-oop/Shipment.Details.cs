using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_5_oop
{
    
    
    internal partial class Shipment
    {
        public string TrackingStatus { get; set; }

        public partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to : {newStatus}");
        }


    }
}
