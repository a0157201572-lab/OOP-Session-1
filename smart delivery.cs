using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment_1
{
    internal struct smart_delivery
    {
        #region part2 -1
        // 1-create a DeliveryAddress struct
        public struct DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return BuildingNumber + " " + Street + ", " + City;
            }
        }
        #endregion
        
    }
}
