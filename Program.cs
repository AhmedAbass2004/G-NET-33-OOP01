using oop__1;

#region Part 1
// Q1 : Explain with code example how class and struct behave differently
// A : class is a reference type, while struct is a value type.
// This means that when creation an instance of a class, it is stored on the heap and accessed through a reference.
// while when creation an instance of a struct, it is stored on the stack and accessed directly. 

// MyClass class1 = new MyClass();
// class1.Value = 10;
// MyClass class2 = class1; // class2 references the same object as class1
// class2.Value = 20;
// Console.WriteLine(class1.Value); // Output: 20
// MyStruct struct1 = new MyStruct();
// struct1.Value = 10;
// MyStruct struct2 = struct1; // struct2 is a copy of struct1
// struct2.Value = 20;
// Console.WriteLine(struct1.Value); // Output: 10

// /*
// Q2 : Explain the difference between public and private access modifiers with an example. 
// A : The public access modifier allows members of a class to be accessed from outside the class,
// while the private access modifier allows only internal access to members of a class within the class itself.
// */

// MyClass myClass = new MyClass();
// myClass.Value = 10; // This is allowed because Value is public
// // myClass.PrivateValue = 20; // Error, Can't be accessed

// /*
// Q3 : Describe the steps to create and use a class library in Visual Studio.
// A :
// 1. Create a new project.
// 2. Select "Class Library" as the project template and give it a name.
// 3. Drag and drop the class library project into main project 
// or add a reference to the class library in main project.

// Q4 : What is a class library? Why do we use class libraries?
// A : A class library is a collection of classes and other types that can be used in other applications.
// */


// class MyClass
// {
//     public int Value;
//     private int PrivateValue;
// }

// struct MyStruct
// {
//     public int Value;
// }
#endregion


#region Part 2
String? movieName = null;
TicketType type;
char seatRow;
int seatNumber;
double price;
double discountAmount;
const double taxPercentage = 14;

while(movieName == null)
{
    Console.Write("Enter movie name: ");
    movieName = Console.ReadLine();
}
Console.Write("Enter ticket type (0 = Standard, 1 = VIP, 2 = IMAX): ");
int typeNumber = int.Parse(Console.ReadLine() ?? "0");
type = (TicketType)typeNumber;
Console.Write("Enter seat row: ");
seatRow = Console.ReadLine()?[0] ?? 'A';
Console.Write("Enter seat number: ");
seatNumber = int.Parse(Console.ReadLine() ?? "0");
Console.Write("Enter price: ");
price = double.Parse(Console.ReadLine() ?? "0");
Console.WriteLine("Enter discount amount: ");
discountAmount = double.Parse(Console.ReadLine() ?? "0");

Ticket ticket = new Ticket(movieName, type, seatRow, seatNumber, price);

Console.WriteLine("\n======= Ticket Info =======");
ticket.PrintTicket();
System.Console.WriteLine("Total (Tax 14%): " + ticket.CalcTotal(taxPercentage)); 

System.Console.WriteLine("\n==== After Discount ====");
System.Console.WriteLine("Discount Before: " + discountAmount);
ticket.ApplyDiscount(ref discountAmount);
System.Console.WriteLine("Discount After: " + discountAmount);
ticket.PrintTicket();
System.Console.WriteLine("Total (Tax 14%): " + ticket.CalcTotal(taxPercentage)); 


#endregion