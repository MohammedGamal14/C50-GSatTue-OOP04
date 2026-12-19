namespace oop4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /* a) What is Abstraction in OOP?
               Answer: Showing only what an object does and hiding how it does it. We define
               the essential members (like EstimatedCost) and leave the details to the classes.

               b) Why is abstraction one of the four pillars of OOP?
               Answer: It reduces complexity, lets us change the details without breaking the code
               that uses them, and makes it easy to add new types (new shipment types) later. */
            #endregion


            #region Q2
            /* a) Difference between an Abstract Class and an Interface?
               Answer: An abstract class can have fields, constructors, and implemented members
               besides abstract ones, and it is a base for related classes (is-a). An interface is
               only a contract of members (no fields or constructors) that any class can implement.

               b) When to choose an Interface instead of an Abstract Class?
               Answer: When unrelated classes must share a capability (like ITrackable) or when a
               class needs more than one contract.

               c) Can a class inherit from multiple abstract classes? Multiple interfaces?
               Answer: No, a class can inherit from only one class (abstract or not).
               Yes, it can implement as many interfaces as needed. */
            #endregion

            #region a, b, c. Create the three shipments
            Console.WriteLine("--- Standard Shipment Data ---");
            StandardShipment standardShipment = ReadStandardShipment();

            Console.WriteLine("--- Express Shipment Data ---");
            ExpressShipment expressShipment = ReadExpressShipment();

            Console.WriteLine("--- International Shipment Data ---");
            InternationalShipment internationalShipment = ReadInternationalShipment();
            #endregion

            #region d. Add all shipments to the DeliveryCenter
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            deliveryCenter.CenterName = InputHelper.ReadNonEmptyString("Enter Delivery Center Name: ");
            AddToCenter(deliveryCenter, standardShipment);
            AddToCenter(deliveryCenter, expressShipment);
            AddToCenter(deliveryCenter, internationalShipment);
            Console.WriteLine();
            #endregion

            #region e. Print all shipment details
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center : " + deliveryCenter.CenterName);
            Console.WriteLine("==========================================");
            Console.WriteLine();
            deliveryCenter.PrintAllShipments();
            #endregion

            #region f. Print the tracking status of every shipment
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            deliveryCenter.PrintTrackingStatuses();
            #endregion

            #region g. Print the insurance cost of every shipment
            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");
            DeliveryReport.PrintInsurance(standardShipment);
            DeliveryReport.PrintInsurance(expressShipment);
            DeliveryReport.PrintInsurance(internationalShipment);
            #endregion

            #region h. ITrackable[] array
            Console.WriteLine("==========================================");
            Console.WriteLine("ITrackable[]");
            ITrackable[] trackableShipments = { standardShipment, expressShipment, internationalShipment };
            foreach (ITrackable currentTrackable in trackableShipments)
            {
                DeliveryReport.PrintShipment(currentTrackable);
            }
            #endregion

            #region i. IInsurable[] array
            Console.WriteLine("==========================================");
            Console.WriteLine("IInsurable[]");
            IInsurable[] insurableShipments = { standardShipment, expressShipment, internationalShipment };
            foreach (IInsurable currentInsurable in insurableShipments)
            {
                Console.WriteLine(currentInsurable.CalculateInsurance().ToString("F2") + " EGP");
            }
            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            #endregion


        }
        #region  Helper methods
        static DeliveryAddress ReadAddress()
            {
                string city = InputHelper.ReadNonEmptyString("City: ");
                string street = InputHelper.ReadNonEmptyString("Street: ");
                int buildingNumber = InputHelper.ReadPositiveInt("Building Number: ");
                return new DeliveryAddress(city, street, buildingNumber);
            }

            static StandardShipment ReadStandardShipment()
            {
                string trackingCode = InputHelper.ReadNonEmptyString("Tracking Code: ");
                string description = InputHelper.ReadNonEmptyString("Description: ");
                decimal weight = InputHelper.ReadPositiveDecimal("Weight: ");
                decimal deliveryFee = InputHelper.ReadPositiveDecimal("Delivery Fee: ");
                DeliveryAddress destination = ReadAddress();
                Console.WriteLine();
                return new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
            }

            static ExpressShipment ReadExpressShipment()
            {
                string trackingCode = InputHelper.ReadNonEmptyString("Tracking Code: ");
                string description = InputHelper.ReadNonEmptyString("Description: ");
                decimal weight = InputHelper.ReadPositiveDecimal("Weight: ");
                decimal deliveryFee = InputHelper.ReadPositiveDecimal("Delivery Fee: ");
                DeliveryAddress destination = ReadAddress();
                decimal extraFee = InputHelper.ReadNonNegativeDecimal("Extra Fee: ");
                Console.WriteLine();
                return new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, extraFee);
            }

            static InternationalShipment ReadInternationalShipment()
            {
                string trackingCode = InputHelper.ReadNonEmptyString("Tracking Code: ");
                string description = InputHelper.ReadNonEmptyString("Description: ");
                decimal weight = InputHelper.ReadPositiveDecimal("Weight: ");
                decimal deliveryFee = InputHelper.ReadPositiveDecimal("Delivery Fee: ");
                DeliveryAddress destination = ReadAddress();
                string destinationCountry = InputHelper.ReadNonEmptyString("Destination Country: ");
                decimal customsFee = InputHelper.ReadNonNegativeDecimal("Customs Fee: ");
                Console.WriteLine();
                return new InternationalShipment(trackingCode, description, weight, deliveryFee,
                                                 destination, destinationCountry, customsFee);
            }

            static void AddToCenter(DeliveryCenter deliveryCenter, Shipment shipment)
            {
                if (deliveryCenter.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment Added Successfully.");
                }
                else
                {
                    Console.WriteLine("Delivery center is full.");
                }
            }
            #endregion
    }
}
