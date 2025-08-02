using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractVsInterface
{
    /*
     * Abstract class                                                       Interface
     * Abstract keyword                                                     Interface keyword
     * Should use override keyword to implement abstract methods             No override keyword needed
     * Can have non -abstract methods with implementation                   By default, all methods are abstract
     * cannot implement multiple inheritance                              Used mainly to implement multiple inheritance
     * In abstract class we give access modifier in
     * base and derived class methods.                                    In interface no need to give access modifier by default it is public
     * Partially implemented methods are allowed in abstract class     No partial implementation allowed
     * can contain fields                                              cannot contain fields
     * by default access modifier of abstract class
     * members will be private..                             by default access modifier of interface members will be public
     * 
     * 
     * Benefits of OOPS:
     * Modularity: Code is divided into smaller, manageable pieces.(Achieving by classes)
     * Reusability: Code can be reused across different parts of the application.(Achieving by inheritance)
     * Extensibility: New functionality can be added without modifying existing code.(Achieving by polymorphism)
     * Reimplementation: Existing code can be modified or extended without affecting other parts of the application.(Achieving by encapsulation)
     * Security: Access to data and methods can be controlled, ensuring that only authorized code can interact with them.(Achieving by encapsulation)
     * By access modifiers we can achieve security.
     * 
     * Memory Management: OOP languages often provide automatic memory management through garbage collection, reducing the risk of memory leaks and improving application stability.
     * What is Memory Management?
     * Memeory Management is a process of allocating and deallocating memory for objects in a program. It ensures that memory is used efficiently and prevents memory leaks, which can occur when memory is allocated but not properly released.
     * 
     * In .net memeory management is done by Garbage Collector.
     * Garbage collector is a integral component of clr
     * clr is an integral component of .net framework
     * 
     * Managed code is the code that runs under the control of the CLR (Common Language Runtime) in .NET. It is executed within a managed environment, which provides services such as memory management, type safety, and exception handling.
     * Managed Heap is the area of memory where managed objects are allocated. The garbage collector automatically manages this heap, reclaiming memory from objects that are no longer in use.
     * Manged Heap:
     * Heap is a data structure used for dynamic memory allocation.
     * It allows objects to be allocated and deallocated at runtime,
     * providing flexibility in memory usage.
     * To perform memory management in .NET, the CLR uses a garbage collector (GC) that automatically reclaims memory from objects that are no longer in use.
     * GC will do 2 duties:
     * 1)Allocate memory for new objects.
     * 2)Deallocate memory for objects that are no longer in use.
     * 
     * Allocation of memory for new objects is done in the managed heap.
     * When a new object is created by the application garbage collector
     * will allocate memory for newly created object in the managed heap data sructure
     * where exeactly next available memory is allocated for the new object. or next pointer is pointing.
     * 
     * Next object pointer will be pointing to the next available memory or next 
     * object empty location in the managed heap.
     * Let us assume the heap will be occupied by couple of objects
     * 
     * 
     *    <==next object pointer==>
     * objC
     * objB
     * objA
     * 
     * Let us assume application is creating a new object objD
     * garbage collector will allocate memory for objD in the managed heap data structure
     * where exactly next available memory is allocated for the new object and 
     * next object pointer will be updated to point to the next available memory
     * 
     * Managed heap data structure will look like this after creating objD
     * 
     *    <==next object pointer==>
     * objD
     * objC
     * objB
     * objA
     * 
     * In this way garbage collector will allocate memory for new objects in the managed heap data structure.
     * There is chance of out of memory.
     * To overcome this issue garbage collector will deallocate memory for objects that are no longer in use.
     * 
     * Deallocating memory:
     * Deallocating memory is the process of releasing memory that is no longer needed by the application.
     * It has done in two steps
     * 1)Recognizing unused objects/unreferenced objects.
     * 2)collection process.
     * 
     * 1) Recognizing unused objects/unreferenced objects:
     * what is unreferenced object?
     * The object which is not pointing by any referece variable is called unreferenced object or unsed object.
     * As part of decollection process garbage collector will recognize unreferenced objects and it 
     * will give a tag called "unused" to those objects.
     * 
     * Managed heap data structure will look like this after recognizing unreferenced objects
     * 
     *      <==next object pointer==>
     * objD
     * objC (unused)
     * objB 
     * objA (unused)
     * in this case objC and objA are unreferenced objects.
     * It will recognize unreferenced objects by traversing the managed heap data structure
     * 2) Collection process:
     * To implement collection process garbage collection will 
     * depend on generation algorithm.
     * According to generation algorithm managed heap is divided into three generations
     * 1) Generation 0:it will contain newly created objects.
     * 2) Generation 1:it will contain objects that survived the first collection./
     * will contain just before created objects.
     * 3) Generation 2:it will contain objects that survived multiple collections/
     * will contain long before objects.
     * 
     * Managed heap will divied into 3 blocks.
     * 
     * Gen 0
     * 
     * Gen 1
     * 
     * Gen 2
     * 
     * What is collection process?
     * Collection process is the process of reclaiming memory from unreferenced objects.
     * Collection process is nothing but destroying all unsed objects with 
     * in the current generation and moving the surviving objects to the next generation.
     * ex:generation 0 will be destroyed and surviving objects will be moved to generation 1.
     * 
     * How garbage collector will do collection process?
     * Whenever an application is running, garbage collector will monitor the managed heap data structure
     * It will check whether there are any unreferenced objects in the managed heap data structure.
     * 
     * Whene ever an application is initalized all the generations will be empty.
     * 
     * Mangaged heap data structure will look like this
     *        Gen 0
     *        
     *        Gen 1
     *        
     *        Gen 2
     *        
     * Whenever new object is created by the application garbage collector will allocate memory for the
     * new object in the managed heap data structure that is in generation 0 continuously till 
     * generation 0 is full.
     * Whenever generation 0 is full garbage collector will do collection process with in generation 0
     * is nothing but destroying all unreferenced objects with in generation 0 and moving 
     * all surviving objects/used to generation 1.
     * Whenever generation 0 and generation 1 is full garbage collector will do collection process
     * with in generation 1 first is nothing but destroying all unreferenced objects with in generation 1
     * to generation 2.
     * Whenever generation 0, generation 1 and generation 2 is full garbage collector will do collection process
     * with in generation 2 first is nothing but destroying all unreferenced objects with in generation 2
     * and moving all surviving objects to generation 2.
     * This process will continue till the application is running.
     * This collection process is called as "Garbage Collection" in .NET.
     * This is cycling process.
     * Finally , garbage collector will deallocate memory for unreferenced objects
     * 
     * For example:
     * let us assume application is creating 3 objects with in generation 0
     * Managed heap data structure will look like this
     * objC
     * objB===>unused
     * objA Gen 0
     * 
     *      Gen 1
     *      
     *      Gen 2
     *      
     *      According to generation algorithm garbage collector will do collection process
     * Managed heap data structure will look like this after collection process
     * 
     *  
     *      Gen 0
     * objC
     * objA Gen 1
     * 
     *      Gen 2
     *      
     *  when newly created object will be allocated into generation 0.
     *  Managed heap
     *  objF
     *  objE
     *  objD==>unsed 
     *         Gen 0
     *         
     *         
     *  objC
     *  objA==>Gen1'
     *  
     *  
     *         Gen2
     *         
     *         next step
     *         
     *         Gen 0
     *   objF
     *   objE
     *   objc
     *   objA  gen 1
     * 
     */
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
