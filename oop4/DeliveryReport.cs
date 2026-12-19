using System;
using System.Collections.Generic;
using System.Text;

namespace oop4
{
    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }
        public static void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine(shipment.GetType().Name + " Insurance : "
                              + shipment.CalculateInsurance().ToString("F2") + " EGP");
        }
    }
}
