using System.Net.NetworkInformation;

internal class Program
{
    // Without paramenter
    public static (string Name,int Age) Show()
    {
        return ("Durgesh",34);
    }
    // With Parameter
    public static (string Name,bool isValid) NameValidate(string name)
    {
        if(name.Equals("Durgesh"))
        {
            return ("Welcome Durgesh",true);
        }
        else
        {
           return ("Its not you !",false);
        }
    }
    public static (string Name, int Age, double Height) GetStudent()
    {
        return ("Durgesh Rajput", 32, 5.4);
    }
    private static void Main(string[] args)
    {
        // Declration and Initilization
        //var student = ("Durgesh", 30, 5.4);
        
        // Accessing Tuple Elements
        //Console.WriteLine($"Name : {student.Item1}\nAge : {student.Item2}\nHeight :{student.Item3}");

        // Set data type
        // (string,int,double) student = ("Durgesh", 30, 5.4);
        // Console.WriteLine(student.Item1);
        // Console.WriteLine(student.Item2);
        // Console.WriteLine(student.Item3);

        // Named Tuple Fields
        // (string Name, int Age, double Height) student =  ("Durgesh", 30, 5.4);
        // // Reassign tuple element value
        // student.Age = 32;
        // Console.WriteLine(student.Name);
        // Console.WriteLine(student.Age);
        // Console.WriteLine(student.Height);

        // Equility Tuple

        // (string Name, int Age, double Height) t1 = ("Durgesh",32,5.4);
        // (string Name, int Age, double Height) t2 = ("Durgesh1",32,5.4);

        //  if(t1.Name.Equals(t2.Name))
        // {
        //     System.Console.WriteLine("Name is equal");
        // }else
        // {
        //     System.Console.WriteLine("Not equal");
        // }

        // Tuple As Method Return Type

        //    var res =  Show();
        //    System.Console.WriteLine($"Name is : {res.Name} and Age is :{res.Age}");

        //    var validate = NameValidate("Durgesh Rajput");

        //    if(validate.isValid)
        //     {
        //         System.Console.WriteLine($"Welcome : {validate.Name}");
        //     }
        //     else
        //     {
        //         System.Console.WriteLine("Better luck next time");
        //     }

        // Tuple Deconstruction/Unpacking
        // There are different ways to deconstruciton
     // First Way
        // (String stdName, int stdAge, double stdHeight) = GetStudent();
        // System.Console.WriteLine(stdName);
    // Second Way
        // var(stdName,stdAge,stdHeight) = GetStudent();
    // Third Way
       (string stdName, _, _) = GetStudent();
       System.Console.WriteLine(stdName);

    }
}