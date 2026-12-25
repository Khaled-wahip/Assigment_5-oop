using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_5_oop
{
    internal class DeliveryAddress
    {
        public string City { get; set; }
        //public string Street { get; set; }
        //public int BuildingNumber { get; set; }
        public DeliveryAddress(string City)
        {
            this.City = City;
            // this.Street = Street;
            //this.BuildingNumber = BuildingNumber;
        }


        //override public string ToString()
        //{
        //    return $"City: {City}, Street: {Street}, Building Number: {BuildingNumber}";
        //}

    }
}
