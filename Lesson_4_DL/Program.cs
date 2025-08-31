using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Lesson_4_DL.Model;
using Lesson_4_DL.DataLayer;
using static System.Console;
using System.Diagnostics.Eventing.Reader;

namespace Lesson_4_DL /// DataLayer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CustomerModel cust1 = DL.Customer.ByID(1);
            CustomerModel cust2 = DL.Customer.ByID(2);

            Console.WriteLine(cust1);
            Console.WriteLine(cust2);

            int id = DL.Customer.Insert(new CustomerModel (0, "FN_Insert", "LN_NEW", new DateTime(2024, 3, 15)));
            Console.WriteLine(id);


            List<CustomerModel> customers = DL.Customer.All();
            foreach (CustomerModel customer in customers) { Console.WriteLine(customer); }

            bool res = DL.Customer.Delete(9006);
            if (res)  Console.WriteLine($"Служащий с номером {id} удален");
            else Console.WriteLine($"Служащий с номером {id} не найден");

            // update
            
            //CustomerModel cust3 = new CustomerModel(12016, "FN_NEW", "LN_NEW", new DateTime(2024, 3, 15));
            //bool update = DL.Customer.Update(cust3);
            //if (update)
            //{
            //    Console.WriteLine("Данные обновлены.");
            //}
            //else
            //{
            //    Console.WriteLine("Обновление не удалось.");
            //}



        }
    }
}
