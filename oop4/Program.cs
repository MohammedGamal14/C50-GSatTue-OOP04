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
        }
    }
}
