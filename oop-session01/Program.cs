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

            DeliveryAddress deliveryAddress1 = new DeliveryAddress("Cairo", "26 July Street" , 15);
            DeliveryAddress deliveryAddress2 = deliveryAddress1;
            deliveryAddress2.City = "Mansoura";
            deliveryAddress2.Street = "ElGomhoreya Street";
            deliveryAddress2.BuildingNumber = 40;

            Console.WriteLine(deliveryAddress1.GetFullAddress()); ;
            Console.WriteLine(deliveryAddress2.GetFullAddress()); ;
            
            #endregion
        }
    }
}
