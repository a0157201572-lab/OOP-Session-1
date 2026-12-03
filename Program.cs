using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography.X509Certificates;
using static OOP_Assignment_1.smart_delivery;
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






            #endregion

        }
    }
}
