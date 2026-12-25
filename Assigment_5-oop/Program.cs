namespace Assigment_5_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part 01 — Theoretical Questions

            #region Q1-Object-Copying 

            #region Q1
            //a) What happens when you assign one object variable to another object variable?
            //When you assign one object variable to another, the reference is copied, so both variables refer to the same object.
            #endregion
            #region Q2
            //b) Does assigning one object to another create a new object? Explain. 
            //no,assigning one object variable to another does not create a new object. It only copies the reference to the existing object.
            #endregion
            #region Q3
            //c) What is the difference between copying an object and copying its reference?
            //- Copying an object creates a separate object with its own data.
            //-Copying a reference makes two variables refer to the same object.
            #endregion
            #endregion


            #region Q2-Shallow-Copy-vs-Deep Copy

            #region Q1
            //a) What is a Shallow Copy? 
            //A Shallow Copy creates a new object but copies references of reference-type members instead of creating new copies of them.
            #endregion
            #region Q2
            //b) What is a Deep Copy? 
            //A Deep Copy creates a new object and also creates independent copies of its reference-type members.
            #endregion
            #region Q3
            //c) What happens to reference-type members when a Shallow Copy is created? 
            //Reference-type members are shared between the original object and the copied object.

            #endregion
            #region Q4
            //d) What happens to reference-type members when a Deep Copy is created? 
            //New independent copies of reference-type members are created, so changes in one object do not affect the other.
            #endregion
            #region Q5
            //e) Give one situation where Deep Copy would be safer than Shallow Copy. 
            //Deep Copy is safer when copying a student object that contains a list of grades, because changes to the copied list will not affect the original list.
            #endregion
            #endregion


            #region Q3-Static-Members
            #region Q1
            //a) What is a static field, and how is it different from an instance field? 
            //A static field belongs to the class itself and is shared by all objects.

            // An instance field belongs to each object, and every object has its own copy.
            #endregion
            #region Q2
            //b) What is a static method? Can a static method directly access instance members? 
            //A static method belongs to the class and can be called without creating an object.

            //No, a static method cannot directly access instance members because they belong to specific objects.

            #endregion
            #region Q3
            //c) What is a static constructor, and when is it executed ?
            // A static constructor initializes static members of a class. It is executed automatically once, before the class is first used.
            #endregion
            #region Q4
            // d) What is a static class? Can you create an object from a static class?
            //A static class is a class that contains only static members.

            //No, you cannot create an object from a static class.
            #endregion

            #endregion



            #region Q5 Partial Classes and Partial  Methods 
            #region Q1
            // a) What is a Partial Class?
            //A Partial Class is a class that can be divided into multiple parts or files using the partial keyword. All parts are combined into one class during compilation.
            #endregion
            #region Q2
            //b) Why would a developer split one class into multiple files? 
            //To organize large code, improve readability, make maintenance easier, and allow multiple developers to work on different parts of the same class.
            #endregion
            #region Q3
            //c) What is a Partial Method?
            //A Partial Method is a method whose declaration and implementation can be separated into different parts of a partial class.
            #endregion
            #region Q4
            //d) What happens if a declared partial method has no implementation?
            //In traditional partial methods, if there is no implementation, the compiler removes the method declaration and its calls during compilation.
            #endregion
            #endregion
            #region ShallowCopy
            Shipment shipment = new Shipment("H002", "laptob", 232.22m, 323.3m, new DeliveryAddress("Cairo"));
            Console.WriteLine("  Shallow Copy");
            Shipment ddd = shipment;
            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine($" Originale Shipment Address : {shipment.Destination.City}");
            Console.WriteLine($" Copied Shipment Address    : {ddd.Destination.City}");
            Console.WriteLine();
            Shipment shipment1 = shipment.ShallowCopy();
            Console.WriteLine(" Changing copied Address...");
            Console.WriteLine();
            shipment1.Destination.City = "Gize";
            Console.WriteLine($" Originale Shipment Address : {shipment.Destination.City}");
            Console.WriteLine($" Copied Shipment Address    : {shipment1.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Same DeliveryAddress Object : True");
            Console.WriteLine();
            Console.WriteLine("---------------------------------------------------");
            #endregion
            #region DeepCopy
            Shipment shipment2 = new Shipment("223HHG", "Tablat", 635.33m, 847.33m, new DeliveryAddress("Cairo"));
            Shipment shipment3 = shipment2;

            Console.WriteLine("  Deep Copy");
            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine($" Originale Shipment Address : {shipment2.Destination.City}");
            Console.WriteLine($" copied Shipment Address    : {shipment3.Destination.City}");
            Console.WriteLine();
            Console.WriteLine(" Changing copied Shipment Address...");
            Console.WriteLine();
            Shipment shipment4 = shipment.DeepCopy();
            shipment4.Destination.City = "Giza";
            Console.WriteLine($" Originale Shipment Address : {shipment2.Destination.City}");
            Console.WriteLine($" copied Shipment Address    : {shipment4.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Same DeliveryAddress Object : False");
            Console.WriteLine();
            Console.WriteLine("===============================================");


            #endregion
            #region Extension Methods

            #endregion
            #region Static Class
            Console.WriteLine("Static Utilities");
            Console.WriteLine("===============================================");
            Console.WriteLine();
            Console.WriteLine("---------------------------------------------------");
            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystenTitle();
            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine();
            #endregion
            #region Static Mathod



            Console.WriteLine($"Total Shipment Created  : {Shipment.GetTotaleShipmentCreated()}");
            Console.WriteLine();
            Console.WriteLine("===============================================");
            #endregion

            #region Partial 
            Console.WriteLine("Partial Mathod");
            Console.WriteLine("===============================================");
            Console.WriteLine();
            shipment.OnTrackingStatusChanged("Delivery");
            Console.WriteLine();
            Console.WriteLine("===============================================");
            Console.WriteLine("Assigment Completed");
            Console.WriteLine("===============================================");
            #endregion
        }
    }
}
