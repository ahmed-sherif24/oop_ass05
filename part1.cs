
#region : part1
// Q1: What is an interface in C#? => it is as a contract having the properties and methods that class must implemnt this , it it contain what u do without how to do 
// Why do we use interfaces instead of depending on concrete classes directly? => to make the code more flixable and independant 
// Mention at least three benefits of using interfaces. =>  1- loose coupling 
// 2- flexability 
// 3- reusable
// 4- polymorphism


//////////////////////////////////////////////////////////////////////////////////////

//Q2 : Look at the following code and answer the questions below:

//interface IEnglishSpeaker
//{
//    void Greet();
//}

//interface IArabicSpeaker
//{
//    void Greet();
//}

//class Translator : IEnglishSpeaker, IArabicSpeaker
//{
//    public void Greet()
//    {
//        Console.WriteLine("Hello / Ahlan");
//    }
//}
//a) What is the problem with this design? Both interfaces have a method called Greet() — how does the class handle it currently?
//b) How would you fix this so IEnglishSpeaker.Greet() says "Hello" and IArabicSpeaker.Greet() says "Ahlan"? What is this technique called?
//c) After applying your fix, can you call Greet() directly on a Translator object (e.g. translator.Greet())? Why or why not? How do you call each version?

//ans => we make 'Explicit Interface Implementation' 
// void IEnglishSpeaker.Greet()
//{ 
// Console.WriteLine("hello");
//}

// void IArabicSpeaker.Greet()
//{ 
// Console.WriteLine("ahlan");
//}

// => usage ? 

//IEnglishSpeaker e = new Translator();
//e.Greet();     // Hello

//IArabicSpeaker a = new Translator();
//a.Greet();      // Ahlan


/////////////////////////////////////////////////////////

// Q3 : Explain the difference between a shallow copy and a deep copy.
//Shallow Copy: Creates a new object but copies the references of reference-type fields, so both objects share the same referenced data.
//Deep Copy: Creates a new object and also creates copies of all referenced objects, making the copy completely independent.


// When would you use each one?

// Shallow Copy when sharing referenced objects is acceptable or the object contains only value types.
// Deep Copy when you need an independent copy, especially if the object has reference-type fields.

// What is the risk of using a shallow copy when the object has reference-type fields?
//If the object has reference-type fields, changing the referenced object in one copy
//will also affect the other copy because they share the same reference.

///////////////////////////////////////////////////////////
///Q4 : Look at the following code and determine the output. Explain why.

//class Department { public string Name; }
//class Employee
//{
//    public string Title;
//    public Department Dept;
//    public Employee ShallowCopy() => (Employee)this.MemberwiseClone();
//}

//var e1 = new Employee { Title = "Dev", Dept = new Department { Name = "IT" } };
//var e2 = e1.ShallowCopy();
//e2.Title = "QA";
//e2.Dept.Name = "Testing";

//Console.WriteLine($"{e1.Title} - {e1.Dept.Name}");
//Console.WriteLine($"{e2.Title} - {e2.Dept.Name}");


//ans => the two dept name will be "testing"
// why => as we use shallow copy whitch refere to the same reference object 
#endregion
