using OopS1;
using OopS1.Practical;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OopS1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 (a)
            //DeliveryAddress address1 = new DeliveryAddress();
            //DeliveryAddress address2 = new DeliveryAddress();

            //address2 = address1;
            //address2.City = "Egypt";
            //Console.WriteLine(address2);//output: City: Egypt, Street:
            //Console.WriteLine(address1);//output: City: , Street:
            //el struct by deafult is value type so when we assign address1 to address2 it will create a copy of address1 and assign it to address2 so when we change the city of address2 it will not affect the city of address1 because they are two different objects in memory.

            #endregion
            #region Q1 (b)
            //Customer customer1 = new Customer();
            //Customer customer2 = new Customer();

            //customer1 = customer2;
            //customer2.Name = "Ahmed";
            //Console.WriteLine(customer2.Name);//output: Ahmed
            //Console.WriteLine(customer1.Name);//output: Ahmed
            //the class by deafault is reference type so when we assign customer2 to customer1 it will create a reference of customer2 and assign it to customer1 so when we change the name of customer2 it will affect the name of customer1 because they are two references to the same object in memory.


            #endregion
            #region Practical Q1
            //DeliveryAddress delivery1 =new DeliveryAddress("Cairo", "Tahrir", 10);
            //DeliveryAddress delivery2 = delivery1;
            //delivery2 = new DeliveryAddress("Alex", "Elgomhoria", 20);

            //Console.WriteLine(delivery1.GetFullAddress());//output: City: Cairo, Street: Tahrir, Building Number: 10
            //Console.WriteLine(delivery2.GetFullAddress()); //output: City: Alex, Street: Elgomhoria, Building Number: 20


            #endregion
            #region Practical Q2
            //Shipment shipment = new("data","lapTop",5,100,delivery1);
            //shipment.PrintShipment();
            // RESULT OUT PUT       
            //        TrackingCode: data
            //Description: lapTop
            //Weight: 5
            //DeliveryFee: 100
            //Destination: City: Cairo, Street: Tahrir, Building Number: 10
            //EstimatedCost: 125

            #endregion
        }
    }
}
