namespace C50_GSat_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            /*
             a)  What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
             
             => The copy has its own values, so nothing is going to be changed about the original one.

             b)  What happens when a Customer variable is copied into another variable and one variable modifies the object

             => Since we have a reference to the same object, the object will be affected by the modification.
             */
            #endregion

            #region Question 2
            /*
            a) Identify at least three problems with this design from an encapsulation perspective.

            => 1. all member fields are public.
               2. there is no use of properties, so member fields can be accessed easily with wrong values.
               3. struct itself should be internal to be available inside its project only.

            b) How can private fields and public properties improve this design?

            => properties provides validation for data that set to fields.
             */
            #endregion

            #region Part 2 : Practical
            /*Smart Delivery Management System 
            User Story: You are building a simple Smart Delivery Management System for a delivery company. The system 
            man-ages shipment data, delivery addresses, prices, and shipment searching. Build it as a Console Application that 
            reads data from the user and prints shipment information. */

            #region Question 1
            /*Create a DeliveryAddress struct with: 
                • City of type string. 
                • Street of type string. 
                • BuildingNumber of type int. 
                • A constructor that initializes all fields. 
                • A GetFullAddress() method that returns the complete address as one string. 
            Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that 
            the original did not change.*/

            //DeliveryAddress x1 = new DeliveryAddress("City1", "Street1", 123);
            //DeliveryAddress x2 = new DeliveryAddress();

            //x2 = x1;
            //x2.city = "City2";
            //x2.street = "street2";
            //x2.buildingNumber = 456;

            //Console.WriteLine(x1.GetFullAdress());
            //Console.WriteLine(x2.GetFullAdress());
            #endregion

            #region Question 2
            /*.Ceate a Shipment struct*/
            #endregion

            #region Question 5
            /*Create a DeliveryCenter struct*/
            #endregion

            #region Question 6
            /*In Main, build a Console Application that does the following: 
                a) Create a DeliveryCenter. 
                b) Read data for three shipments from the user. 
                c) Create each Shipment and add it to the DeliveryCenter. 
                d) Print the three shipments using the integer indexer. 
                e) Ask the user to enter a tracking code. 
                f) Search for the shipment using the string indexer. 
                g) Print the shipment if found; otherwise print:Shipment not found.  
                h) Demonstrate the DeliveryAddress struct copy behavior.*/

            DeliveryCenter delivery = new DeliveryCenter(10);


            DeliveryAddress address1 = new DeliveryAddress();
            Shipment s1 = new Shipment();

            Console.WriteLine($"Enter Shipment 1 Data: ");
            Console.WriteLine("Tracking Code: ");
            s1.TrackingCode = Console.ReadLine()!;
            Console.WriteLine("Description: ");
            s1.Description = Console.ReadLine()!;
            Console.WriteLine("Weight: ");
            s1.Weight = decimal.Parse(Console.ReadLine()!);
            Console.WriteLine("Delivery Fee: ");
            s1.DeliveryFee = decimal.Parse(Console.ReadLine()!);
            Console.WriteLine("City: ");
            address1.city = Console.ReadLine()!;
            Console.WriteLine("Street: ");
            address1.street = Console.ReadLine()!;
            Console.WriteLine("Building Number: ");
            address1.buildingNumber = int.Parse(Console.ReadLine()!);
            s1.Destination = address1;
            delivery[0] = s1;



            DeliveryAddress address2 = new DeliveryAddress();
            Shipment s2 = new Shipment();

            Console.WriteLine($"Enter Shipment 2 Data: ");
            Console.WriteLine("Tracking Code: ");
            s2.TrackingCode = Console.ReadLine()!;
            Console.WriteLine("Description: ");
            s2.Description = Console.ReadLine()!;
            Console.WriteLine("Weight: ");
            s2.Weight = decimal.Parse(Console.ReadLine()!);
            Console.WriteLine("Delivery Fee: ");
            s2.DeliveryFee = decimal.Parse(Console.ReadLine()!);
            Console.WriteLine("City: ");
            address2.city = Console.ReadLine()!;
            Console.WriteLine("Street: ");
            address2.street = Console.ReadLine()!;
            Console.WriteLine("Building Number: ");
            address2.buildingNumber = int.Parse(Console.ReadLine()!);
            s2.Destination = address2;
            delivery[1] = s2;



            DeliveryAddress address3 = new DeliveryAddress();
            Shipment s3 = new Shipment();

            Console.WriteLine($"Enter Shipment 1 Data: ");
            Console.WriteLine("Tracking Code: ");
            s3.TrackingCode = Console.ReadLine()!;
            Console.WriteLine("Description: ");
            s3.Description = Console.ReadLine()!;
            Console.WriteLine("Weight: ");
            s3.Weight = decimal.Parse(Console.ReadLine()!);
            Console.WriteLine("Delivery Fee: ");
            s3.DeliveryFee = decimal.Parse(Console.ReadLine()!);
            Console.WriteLine("City: ");
            address3.city = Console.ReadLine()!;
            Console.WriteLine("Street: ");
            address3.street = Console.ReadLine()!;
            Console.WriteLine("Building Number: ");
            address3.buildingNumber = int.Parse(Console.ReadLine()!);
            s3.Destination = address3;
            delivery[2] = s3;

            s1.PrintShipment();
            s2.PrintShipment();
            s3.PrintShipment();





            #endregion
            #endregion
        }

        #region Part 2 : Question 1
        public struct DeliveryAddress
        {
            internal string city;
            internal string street;
            internal int buildingNumber;

            internal DeliveryAddress(string city, string street, int buildingNumber)
            {
                this.city = city;
                this.street = street;
                this.buildingNumber = buildingNumber;
            }

            internal string GetFullAdress()
            {
                return $"City: {city} | Street: {street} | Building Number: {buildingNumber}";
            }
        }
        #endregion

        #region Part 2 : Question 2
        public struct Shipment
        {
            string? trackingCode;
            string? description;
            decimal weight;
            decimal deliveryFee;
            DeliveryAddress destination;

            public DeliveryAddress Destination
            {
                get
                {
                    return destination;
                }
                set
                {
                    destination = value;
                }
            }

            public string TrackingCode
            {
                get
                {
                    return trackingCode!;
                }
                set
                {
                    if (value is not null && value != " " && value != string.Empty)
                        trackingCode = value;
                }
            }

            public string Description
            {
                get
                {
                    return description!;
                }
                set
                {
                    if (value is not null && value != " " && value != string.Empty)
                        description = value;
                }
            }

            public decimal Weight
            {
                get
                {
                    return weight;
                }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get
                {
                    return deliveryFee;
                }
                set
                {
                    if (value > 0)
                        deliveryFee = value;
                }
            }

            public decimal EstimatedCost => DeliveryFee + (Weight * 5m);

            public Shipment(string trackingCode)
            {
                TrackingCode = trackingCode;
                Description = "Unknown";
                Weight = 1;
                DeliveryFee = 50m;
                Destination = default!;
            }

            public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                DeliveryFee = newFee;
            }

            public void PrintShipment()
            {
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight}");
                Console.WriteLine($"Delivery Fee: {DeliveryFee}");
                Console.WriteLine($"Destination:\n{destination.GetFullAdress()}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            }


        }
        #endregion

        #region Part 2 : Question 5, 6
        struct DeliveryCenter
        {
            private Shipment[] Shipment;
            private int size;
            public int Size
            {
                get
                {
                    return size;
                }
                set
                {
                    if (value > 0 && value < 11)  // في السؤال اللي فات كنت كاتب Size بدل value والمشكلة ظهرت هنا لما كنت بحاول اعمل set عشان كدا عدلتها ف السؤال ده
                        size = value;
                }
            }
            public DeliveryCenter(int size)
            {
                Size = size;
                Shipment = new Shipment[this.size];
            }

            public DeliveryCenter()
            {
                Shipment = new Shipment[10];
            }

            public Shipment this[int position]
            {
                get
                {
                    if (position >= 0 && position < 10)
                        return Shipment[position];
                    else
                        return default!;
                }
                set
                {
                    if (position >= 0 && position < Shipment.Length)
                        Shipment[position] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    foreach (Shipment item in Shipment)
                    {
                        if (item.TrackingCode == trackingCode)
                        {
                            return item;
                        }
                    }
                    return default!;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                for (int i = 0; i < Shipment.Length; i++)
                {
                    if (Shipment[i].TrackingCode is null)
                    {
                        Shipment[i] = shipment;
                        return true;
                    }
                }
                return false;
            }
        }
        #endregion
    }
}
