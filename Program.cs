using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography.X509Certificates;
using static OOP_Assignment_1.smart_delivery;
using static OOP_Assignment_1.smart_delivery.Shipment;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP_Assignment_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Quesstion 1

            //    Public struct DeliveryAddress
            //{
            //    public string city;
            //    public string street;
            //}
            //public class Customer
            //{
            //    public string name;

            //}

            // A- DeliveryAddress is a struct, which is a Value Type.
            // When we copy a struct, a new independent copy is created. Modifying the copy does not affect the original variable.

            // B- Customer is a class, which is a Reference Type.
            //When we copy a class variable, both variables refer to the same object in memory. Therefore, modifying the object through one variable affects the other variable.


            #endregion

            #region Question 2

            //    Public struct shipment
            //{
            //    public string Destination;
            //    public double Weight;
            //    public decimal DeliveryFee;
            //}

            // A- 
            //* All fields are public, so anyone can access and modify them directly.
            //* There is no validation to prevent invalid values.
            //* The object can contain incorrect data, such as negative weight or delivery fee.
            //* The internal data is not protected.

            //B-
            //We can use private fields and public properties to apply Encapsulation.

            //*Private fields protect the internal data.
            //*Public properties control access to the fields.
            //*Properties can validate values before assigning them.
            //*Invalid values can be rejected while keeping the previous valid value.


            #endregion

            #region part 2

            #region Question 1
            //DeliveryAddress address1 =
            //  new DeliveryAddress("Cairo", "Tahrir Street", 15);

            //DeliveryAddress address2 = address1;

            //address2.Street = "Makram Ebeid Street";
            //address2.BuildingNumber = 20;

            //Console.WriteLine("Original: " + address1.GetFullAddress());

            //Console.WriteLine("Copied: " + address2.GetFullAddress());


            #endregion

            #region Question 6
            //In Main, build a Console Application that does the following:

            //a.Create a DeliveryCenter.
            //b.Read data for three shipments from the user.
            // c.Create each Shipment and add it to the DeliveryCenter.
            //d.Print the three shipments using the integer indexer.
            //e.Ask the user to enter a tracking code.
            //f.Search for the shipment using the string indexer.
            //g.Print the shipment if found; otherwise print "Shipment not found".
            //h.Demonstrate the DeliveryAddress struct copy behavior.

            //-----------------------------------------------------------------------


                DeliveryCenter center = new DeliveryCenter();
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("Enter Shipment " + (i + 1) + " Data");

                    Console.Write("Tracking Code: ");
                    string code = Console.ReadLine();

                    Console.Write("Description: ");
                    string description = Console.ReadLine();

                    Console.Write("Weight: ");
                    double weight = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Delivery Fee: ");
                    decimal fee = Convert.ToDecimal(Console.ReadLine());

                    Console.Write("City: ");
                    string city = Console.ReadLine();

                    Console.Write("Street: ");
                    string street = Console.ReadLine();

                    Console.Write("Building Number: ");
                    int building = Convert.ToInt32(Console.ReadLine());

                    DeliveryAddress address =
                        new DeliveryAddress(city, street, building);

                    Shipment shipment =
                        new Shipment(code, description, weight, fee, address);

                    if (center.AddShipment(shipment))
                        Console.WriteLine("Shipment added successfully.");
                    else
                        Console.WriteLine("Delivery Center is full.");
                }

                
                Console.WriteLine("\n--- All Shipments ---");

                for (int i = 0; i < 3; i++)
                {
                    center[i].PrintShipment();
                    Console.WriteLine();
                }

                
                Console.Write("Enter a tracking code to search: ");

                string searchCode = Console.ReadLine();

                Shipment found = center[searchCode];

                if (found.TrackingCode != null)
                {
                    Console.WriteLine("Shipment found:");
                    found.PrintShipment();
                }
                else
                {
                    Console.WriteLine("Shipment not found");
                }

                
                Console.WriteLine("\n--- Struct Copy Test ---");

                DeliveryAddress original = center[0].Destination;

                DeliveryAddress copied = original;

                copied.Street = "Makram Ebeid Street";
                copied.BuildingNumber = 20;

                Console.WriteLine(
                    "Original Address: " + original.GetFullAddress()
                );

                Console.WriteLine(
                    "Copied Address: " + copied.GetFullAddress()
                );
            }
        }


            #endregion

            #endregion

    }
