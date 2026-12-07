using System.Security.Cryptography;
using System.Threading.Channels;

namespace oop_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01

            /*  
             *  
             *  public struct DeliveryAddress
             *  {
             *     public string City;
             *     public string Street;
             *  }
             *  
             *  public class class Customer
             *  {
             *    public string Name;
             *  }
             *  
             *  
             *  a)  What happens when a DeliveryAddress variable is copied into another variable and the copy is modified? 
             *  
             *      DeliveryAddress is a struct so it is a value type so when it is assigned to another value
             *      a complete independent copy of its data is created so only the copy changes and the original 
             *      variable remains on its value
             *  
             *  
             *  b)  What happens when a Customer variable is copied into another variable and one variable 
             *      modifies the object?
             *      
             *      Customer is a class so it's a reference type so when it assigned to another variable
             *      both refers to the same object in heap so modification changes both
             *  
             */




            #endregion

            #region Question02
            /*
             * public struct Shipment
             *    {
             *      public string
             *      Description; public
             *      double weight ; public 
             *      decimal DeliveryFee;
             *    }
             *    
             *    a) Identify at least three problems with this design from an encapsulation perspective.
             *    1. All Fields are public
             *    2. there is no validations like weight can be set to negative or zero values
             *    3. there is no usage for methods or properties to manage how to set and get values 
             *    
             *    
             *    
             *    b) How can private fields and public properties improve this design?
             *    private fields hide data from outside code and public properties gives a controlled access
             *    to it by using set with validations and using get to get its values
             *    
             *    
             */
            #endregion

            #region Question03
            // Create one DeliveryAddress value, copy it into a second variable, modify the copy,
            // and print both values to prove that the original did not change.

            //DeliveryAddress deliveryAddress1 = new DeliveryAddress("Cairo", "26 July Street" , 15);
            //DeliveryAddress deliveryAddress2 = deliveryAddress1;
            //deliveryAddress2.City = "Mansoura";
            //deliveryAddress2.Street = "ElGomhoreya Street";
            //deliveryAddress2.BuildingNumber = 40;

            //Console.WriteLine(deliveryAddress1.GetFullAddress()); ;
            //Console.WriteLine(deliveryAddress2.GetFullAddress()); ;

            #endregion

            #region Smart Delivery Management System

            // a) a. Create a DeliveryCenter. 

            DeliveryCenter deliveryCenter = new DeliveryCenter();

            // b) Read data for three shipments from the user.

            for(int i = 1; i <= 3; i++)
            {
                Shipment s = ReadShipment(i);
                if (deliveryCenter.AddShipment(s))
                    Console.WriteLine("\nShipment added successfully.\n");
                else
                    Console.WriteLine("\nDelivery center is full.\n");
            }


            // d) Print the three shipments using the integer indexer. 
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("------------- All Shipments -------------");
            Console.ResetColor();
            for (int i = 0; i < 3; i++)
            {
                deliveryCenter[i].PrintShipment();
                Console.WriteLine();
            }


            //e) Ask the user to enter a tracking code. 
            //f) Search for the shipment using the string indexer. 
            //g) Print the shipment if found; otherwise print:Shipment not found. 
            Console.ForegroundColor= ConsoleColor.Green;
            Console.Write("Enter a tracking code to search: ");
            Console.ResetColor();
            string code = Console.ReadLine();
            Shipment found = deliveryCenter[code];

            if (found.TrackingCode != null)
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
            else
                Console.WriteLine("Shipment not found");


            // h) Demonstrate the DeliveryAddress struct copy behavior.

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("------------- Struct Copy Test -------------");
            Console.ResetColor();

            DeliveryAddress address = new DeliveryAddress() 
            {
                City = "Cairo",
                Street = "Tahrir Street",
                BuildingNumber = 15
            };


            DeliveryAddress address1 = address;
            address1.Street = "Makram Ebeid Street";
            address1.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {address.GetFullAddress()}");
            Console.WriteLine($"Address: {address1.GetFullAddress()}");





            #endregion
        }
        
        static Shipment ReadShipment (int number)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Enter Shipment {number} Data");
            Console.ResetColor();

            // Tracking code
            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine();

            // description
            Console.Write("Description: ");
            string description = Console.ReadLine();

            // weight
            double weight;
            bool isParsed;

            do
            {
                Console.Write("Weight: ");
                isParsed = double.TryParse(Console.ReadLine(), out weight);
                if (!isParsed)
                    Console.WriteLine("Invalid Weight");

            } while (!isParsed);


            // delivery fee
            decimal deliveryFee ;

            do
            {
                Console.Write("Delivery Fee: ");
                isParsed = decimal.TryParse(Console.ReadLine(), out deliveryFee);
                if (!isParsed)
                    Console.WriteLine("Invalid Delivery Fee");

            } while (!isParsed);


            // delivery Address
            DeliveryAddress deliveryAddress = new DeliveryAddress();

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            int buildingNo;

            do
            {
                Console.Write("Building Number: ");
                isParsed = int.TryParse(Console.ReadLine(), out buildingNo);
                if (!isParsed)
                    Console.WriteLine("Invalid Building Number");
            } while (!isParsed);


            
            DeliveryAddress address = new DeliveryAddress(city , street , buildingNo);

            return new Shipment(trackingCode, description, weight, deliveryFee, address);
        }
    }
}
