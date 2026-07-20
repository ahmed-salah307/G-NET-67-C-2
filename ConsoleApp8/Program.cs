

            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Numerics;
            using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CSharpAssignment
    {
        class Program
        {
            // Class-level field for scope demonstrations
            static int classField = 100;

            static void Main(string[] args)
            {
                Console.WriteLine("╔════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║           C# FUNDAMENTALS - ASSIGNMENT WITH ANSWERS                ║");
                Console.WriteLine("║                      20 Questions                                  ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════════╝\n");



            #region Question 1: Regions
                // ══════════════════════════════════════════════════════════════════════
                // QUESTION 2: REGIONS
                // ══════════════════════════════════════════════════════════════════════
                //
                // Q: What is the purpose of #region and #endregion directives in C#? 
                //    How do they help in code organization?




                //The purpose of #region and #endregion directives in C# is to specify a block of code,
                //they help in code organization by hiding complex or lengthy sections of code
                // ══════════════════════════════════════════════════════════════════════

                //Nested Region Example
                #region Calculator

                #region Basic Math
    public int Add(int a, int b) => a + b;
                #endregion

            #region Advanced Math
            public int Multiply(int a, int b) => a * b;
            #endregion

                #endregion

                #endregion

            #region Question 2: Variable Declaration - Explicit vs Implicit
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 3: VARIABLE DECLARATION - EXPLICIT VS IMPLICIT
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the difference between explicit and implicit variable 
            //    declaration in C#? Provide examples of both.
            //  The developer explicitly specifies the exact data type,
            //  ( int, string, double) when declaring the variable 


            //The developer uses the var keyword and the compiler automatically  determine
            //the exact data type at compile-time based on the assigned value
            // ══════════════════════════════════════════════════════════════════════



            // EXPLICIT DECLARATION 
            //int studentId = 101;
            //string studentName = "Ahmed";

            // IMPLICIT DECLARATION
            //var score = 95;          
            //var greeting = "Hello";   



            #endregion

            #region Question 3: Constants
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 4: CONSTANTS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Write the syntax for declaring a constant in C#. Why would you use 
            //    a constant instead of a regular variable?
            //


            //const data_type constant_name = value;


            //Safety and Immutability: It ensures that the value cannot be accidentally modified
            // ══════════════════════════════════════════════════════════════════════



            // Constant examples

            //const double Pi = 3.14159;
            //const int MaxPlayers = 4;
            #endregion

            #region Question 4: Class-level vs Method-level Scope
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 4: CLASS-LEVEL VS METHOD-LEVEL SCOPE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Explain the difference between class-level scope and method-level 
            //    scope with examples.
            //


            //Class-level Scope are Variables declared directly inside a class but outside any method
            //They are accessible by any method within that class



            //Method-level Scope  Variables declared inside a specific method
            //They are only accessible within that method and are destroyed as soon as the execution of the
            //method finishes
            // ══════════════════════════════════════════════════════════════════════
            //example
            /* class Example
             {
                 // 1. Class-level scope 
                 int classVar = 100;

                 public void Display()
                 {
                     // 2. Method-level scope 
                     int methodVar = 5;

                     Console.WriteLine(classVar);  
                     Console.WriteLine(methodVar);
                 }
             }
            */
            #endregion

            #region Question 5: Block-level Scope
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 5: BLOCK-LEVEL SCOPE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is block-level scope? Give an example showing a variable that 
            //    is only accessible within a specific block.



            //Block-level scope refers to the visibility of a variable that is restricted to the specific
            //block of code wrapped in curly braces { }
            // ══════════════════════════════════════════════════════════════════════
            //example
            /*
             public void CheckScore(int score)
    {
        if (score >= 50)
        {

            string statusMessage = "Passed!";
            Console.WriteLine(statusMessage); 
        }

        // Console.WriteLine(statusMessage); 
    }
             */
            #endregion

            #region Question 6: Variable Lifetime - Local vs Static
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 6: VARIABLE LIFETIME - LOCAL VS STATIC
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is variable lifetime? Explain the lifetime of local variables 
            //    vs static variables.
            //




            //variable Lifetime is the period of time during which a variable occupies a designated
            //space in the computer's memory while the program is running



            //Local Variables: Their lifetime is short
            //They are created on the Stack when the method/block starts execution


            //Static Variables: Their lifetime is long. They are created when
            //the application starts and remain in memory for the entire duration of the application run

            // ══════════════════════════════════════════════════════════════════════


            #endregion

            #region Question 7: Garbage Collector
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 7: GARBAGE COLLECTOR
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the Garbage Collector in C#? How does it affect the 
            //    lifetime of objects?
            //


            //Garbage Collector in C# is an automatic memory management tool provided by the .NET Common Language Runtime (CLR)
            //Its primary job is to automatically
            //allocate and reclaim (free up) heap memory for an application






            //The GC continuously monitors objects allocated on the Heap   When an object no longer has any active references pointing to it
            // the GC marks it as eligible for destruction
            // ══════════════════════════════════════════════════════════════════════


            #endregion

            #region Question 8: Variable Shadowing
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 8: VARIABLE SHADOWING
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is variable shadowing in C#? Does C# allow shadowing in 
            //    nested blocks within the same method?
            //



            //Variable Shadowing occurs when a variable declared within a specific scope (like a inner block or a method)
            //has the exact same name as a variable declared in an outer scope




            //No, C# does not allow variable shadowing in nested blocks within the same method. If you declare a variable inside a method
            //you cannot declare another variable with the same name inside a nested block
            // ══════════════════════════════════════════════════════════════════════

            #endregion

            #region Question 9: C# Naming Rules
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 9: C# NAMING RULES
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: List five rules that must be followed when naming variables in C#.
            //


            //Start Character
            //Allowed Characters
            //Case Sensitivity
            //No Keywords
            //Uniqueness
            // ══════════════════════════════════════════════════════════════════════

            #endregion

            #region Question 10: Naming Conventions
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 10: NAMING CONVENTIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What naming conventions are recommended for: (a) local variables, 
            //    (b) class names, (c) constants?
            //



            //Local Variables: Use camelCase
            //The first letter of the first word is lowercase
            //and the first letter of each subsequent word is capitalized



            //Class Names: Use PascalCase
            //The first letter of every single word is capitalized


            ///Constants: Use PascalCase as per official Microsoft .NET guidelines
            // ══════════════════════════════════════════════════════════════════════


            #endregion

            #region Question 11: Error Types
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 11: ERROR TYPES
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Compare and contrast syntax errors, runtime errors, and logical 
            //    errors. Provide an example of each.
            //




            //Syntax Errors: Errors that occur when the code violates the grammatical rules of the language
            //They prevent the application from compiling


            //Runtime Errors: Errors that occur while the program is actively running
            //usually due to invalid operations(like dividing by zero)
            //They cause the program to crash


            //Logical Errors: Errors where the code runs successfully without crashing, but produces incorrect or unexpected
            //results because the logic written by the developer is flawed
            // ══════════════════════════════════════════════════════════════════════
            //example
            /*
             // 1. Syntax Error Example
    // int x = 10 // Compiler Error: Missing semicolon ';'

    // 2. Runtime Error Example
    int a = 10, b = 0;
    // int result = a / b; // Exception: DivideByZeroException (Crashes at runtime)

    // 3. Logical Error Example
    // Goal: Check if a number is positive
    int number = -5;
    if (number < 0) { /* Logical flaw if you intended to check for positive numbers */
        }





            #endregion

        #region Question 12: Exception Handling Importance
        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 12: EXCEPTION HANDLING IMPORTANCE
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: Why is exception handling important in C#? What would happen if 
        //    you don't handle exceptions?
        //



        //Exception handling is crucial because it allows a program to deal with
        //unexpected runtime errors gracefully without crashing



        //If you do not handle exceptions,
        //the application will terminate  crash when an error occurs

        // ══════════════════════════════════════════════════════════════════════


        #endregion

        #region Question 13: try-catch-finally
        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 13: TRY-CATCH-FINALLY
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: Write a code example demonstrating try-catch-finally. Explain when 
        //    the finally block executes.
        //



        //The finally block always executes, regardless of whether an exception was thrown or caught
        // ══════════════════════════════════════════════════════════════════════
        /*

         try
    {
        int[] numbers = { 1, 2 };
        Console.WriteLine(numbers[5]); // Throws IndexOutOfRangeException
    }
    catch (IndexOutOfRangeException ex)
    {
        Console.WriteLine("Error: Index was out of bounds!");
    }
    finally
    {
        Console.WriteLine("Cleanup: This line always runs.");
    }



         */
        #endregion

        #region Question 14: Common Built-in Exceptions
        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 14: COMMON BUILT-IN EXCEPTIONS
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: List and explain five common built-in exceptions in C# with 
        //    scenarios when each would occur.
        //




        //NullReferenceException: Occurs when you try to access a method or property on a object variable that is currently null

        //IndexOutOfRangeException: Occurs when you try to access an element in an array or collection using an index that is less than zero or greater than the array bounds

        //DivideByZeroException: Occurs when you attempt to divide any integral number by zero

        //FormatException: Occurs when the format of an argument is invalid( trying to parse the string "abc" into an integer)

        //InvalidOperationException: Occurs when a method call is invalid for the object's current state




        // ══════════════════════════════════════════════════════════════════════


        #endregion

        #region Question 15: Multiple catch Blocks
        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 15: MULTIPLE CATCH BLOCKS
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: Why is the order of catch blocks important when handling multiple 
        //    exceptions? Write code showing correct ordering
        //





        //The order is critical because C# evaluates catch blocks from top to bottom and executes the first match it finds Specific  exceptions
        //must always be placed before general (base) exceptions like
        // ══════════════════════════════════════════════════════════════════════
        //EXAMPLE


        /*


         try
    {
        int x = int.Parse("NotANumber");
    }
    catch 
    {

        Console.WriteLine("Format issue");
    }
    catch (Exception) 
    {

        Console.WriteLine("General error occurred");
    }


         */
        #endregion

        #region Question 16: throw Keyword
        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 16: THROW KEYWORD
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: What is the difference between 'throw' and 'throw ex' when 
        //    re-throwing an exception? Which one preserves the stack trace?
        //







        //throw;: Re-throws the original exception and preserves the entire stack trace, allowing you to trace the exact original line where the error first occurred

        //throw ex;: Clears the previous history and resets the stack trace to the current line, hiding where the error actually started

        // =>> throw is the one that preserves the stack trace and is considered the best practice
        // ══════════════════════════════════════════════════════════════════════
        #endregion

        #region Question 17: Stack and Heap Memory
        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 17: STACK AND HEAP MEMORY
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: Explain the differences between Stack and Heap memory in C#. 
        //    What types of data are stored in each?
        //


        //Stack Memory IS A small fast memory region managed automatically  LIFO order It stores Value Types ( int, double, bool, char) and the actual memory addresses of objects

        //Heap Memory: A large, slower memory region used for dynamic allocation, managed by the Garbage Collector.It stores Reference Types ( class instances, string, arrays, objects)
        // ══════════════════════════════════════════════════════════════════════


        #endregion

        #region Question 18: Value Types vs Reference Types
        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 18: VALUE TYPES VS REFERENCE TYPES
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: Write a code example showing how value types and reference types 
        //    behave differently when assigned to another variable.
        //
        // ══════════════════════════════════════════════════════════════════════
        //EXAMPLE

        /*

         //  VALUE TYPE BEHAVIOR 
    int val1 = 10;
    int val2 = val1; 
    val2 = 20;       

    //  REFERENCE TYPE BEHAVIOR
    int[] arr1 = { 1, 2, 3 };
    int[] arr2 = arr1; 
    arr2[0] = 99;      



         */
        #endregion

        #region Question 19: Object in C#
        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 19: OBJECT IN C#
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: Why is 'object' considered the base type of all types in C#? 
        //    What methods does every type inherit from System.Object?
        //


        //allowing any variable of any type (value type or reference type)
        //to be assigned to an object reference

        /*

         ToString(): Returns a string that represents the current object 

    Equals(object obj): Determines whether the specified object is equal to the current object

    GetHashCode(): Serves as a default hash function, returning a unique integer for hash-based collections 

    GetType(): Returns the exact runtime type  of the current instance


         */
        // ══════════════════════════════════════════════════════════════════════

        #endregion

    }


#endregion
}


    }
}
    }
}

        }
    }
}
