using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG_ICETask
{
    internal class Course
    {
        private int grade; //private field grade storing grade values as an integer type
        public int Grade //public property Grade to make it accessible outside the class
        {
            get { return grade; } //getter returns value within private grade

            set
            {
                if (value >= 0 && value <= 100) //if grade is bigger or equal to 0 or less than or equal to 100 --> otherwise it will be ignored
                {
                    grade = value; //value is assigned to private field grade
                    
                }
            }



        }
       public bool IsPass
        {  get { return grade >= 50; } } //if the grade is greater than or equal to 50, it is true --> otherwise it is false
    }
}

/*
Some things i learned during this ICE activity:
>> The different between private field Grade and public int grade <<
 private int grade is field because it directly stores data in memory, only holds a value (no built in logic)
 public int Grade is a property because it is a controlled interface to access a field which contains logic (validation)
~~ Field store data directly, have no logic, often have basic access control (access modifiers like protected, private and public) and are used to store information/data
~~ Property doesn't usually store data but provide controlled access to that data, does contain logic and certain access controls (getters and setters)
 
* When i was writing my comments, i questioned the difference between a proprty and a field
 */

