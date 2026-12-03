using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment_1
{
    internal struct smart_delivery
    {
        #region part2 
        #region Question 1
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

        #region Question 2 3 
        // 2- create a Shipment struct

        public struct Shipment
        {
            private string trackingCode;
            private string description;
            private double weight;
            private decimal deliveryFee;

            public DeliveryAddress Destination { get; set; }

            public string TrackingCode
            {
                get { return trackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        trackingCode = value;
                }
            }

            public string Description
            {
                get { return description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        description = value;
                }
            }

            public double Weight
            {
                get { return weight; }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { return deliveryFee; }
                private set
                {
                    if (value > 0)
                        deliveryFee = value;
                }
            }

            public decimal EstimatedCost
            {
                get { return DeliveryFee + ((decimal)Weight * 5); }
            }

            // 3- add a constructor overloading to shipment 

            public Shipment(string trackingCode)
            {
                this.trackingCode =
                    string.IsNullOrWhiteSpace(trackingCode)
                    ? "Unknown"
                    : trackingCode;

                description = "Unknown";
                weight = 1;
                deliveryFee = 50;

                Destination = new DeliveryAddress(
                    "Unknown",
                    "Unknown",
                    0
                );
            }

            public Shipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress destination)
            {
                this.trackingCode =
                    string.IsNullOrWhiteSpace(trackingCode)
                    ? "Unknown"
                    : trackingCode;

                this.description =
                    string.IsNullOrWhiteSpace(description)
                    ? "Unknown"
                    : description;

                this.weight = weight > 0 ? weight : 1;

                this.deliveryFee =
                    deliveryFee > 0 ? deliveryFee : 50;

                Destination = destination;
            }
            // 4- add the following methods to  Shipment
            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                {
                    DeliveryFee = newFee;
                }
            }

            public void PrintShipment()
            {
                Console.WriteLine("Tracking Code: " + TrackingCode);

                Console.WriteLine("Description: " + Description);

                Console.WriteLine("Weight: " + Weight + " KG");

                Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");

                Console.WriteLine("Destination: " + Destination.GetFullAddress());

                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }
            // 5- create delivery center struct.
            public struct DeliveryCenter
            {
                private Shipment[] shipments;
                private int count;

                public DeliveryCenter()
                {
                    shipments = new Shipment[10];
                    count = 0;
                }

                // 1- Integer Indexer
                public Shipment this[int index]
                {
                    get
                    {
                        if (index >= 0 && index < count)
                            return shipments[index];

                        return default;
                    }

                    set
                    {
                        if (index >= 0 && index < count)
                            shipments[index] = value;
                    }
                }

                //  String Indexer
                public Shipment this[string trackingCode]
                {
                    get
                    {
                        for (int i = 0; i < count; i++)
                        {
                            if (shipments[i].TrackingCode == trackingCode)
                                return shipments[i];
                        }

                        return default;
                    }
                }

                //  AddShipment Method
                public bool AddShipment(Shipment shipment)
                {
                    if (count >= 10)
                        return false;

                    shipments[count] = shipment;
                    count++;

                    return true;
                }
            }

        }

        #endregion

        #endregion

    }
}
