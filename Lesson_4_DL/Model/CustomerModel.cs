using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_4_DL.Model
{
    public class CustomerModel
    {
        //private object value;

        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        public CustomerModel(int id, string firstName, string lastName, DateTime birthDate) 
        {
            ID = id;
            FirstName = firstName;
            LastName =lastName; 
            BirthDate = birthDate;
            
            

        }

        public override string ToString()
        {
            return $"{ID, 4} {FirstName, -15} {LastName, -15} {BirthDate.ToShortDateString(), -15}";
        }

        //public CustomerModel(int iD, object value)
        //{
        //    ID = iD;
        //    this.value = value;
        //}
    }
}
