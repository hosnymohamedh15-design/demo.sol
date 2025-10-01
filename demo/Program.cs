using ClassLibrary1;
using System.Security;

namespace demo
   
{
    internal class Program
    {
        static void Main(string[] args)
        {
            product p = new product()
            {
                Id = 1,
                Name = "Sample Product",
                Price = 9.99M
            };
            //--------------------------------------------------
            person p1 = new person();
            p1.id = 1;
            p1.name = "hosny";
            p1.Gender = Gender.Male;


            //new==> make g take default value
            Gender g =new Gender();
            Console.WriteLine(g);

            student s1=new student();
            Console.WriteLine("enter date");
            bool isparssed=false;
            Gender genderstd;
            do
            {
                Console.WriteLine("gender");
                isparssed = Enum.TryParse(Console.ReadLine(), out genderstd);

            } while (!isparssed);
            s1.Gender = genderstd;
            Console.WriteLine(s1.Gender);

            //-----------------------
            //User user1 = new User();
            //user1.id = 1;
            //user1.Permision = (Permissions)10;
            //Console.WriteLine(user1.permision);

            //-----------------------
             User user01 = new User();
            //user01.Id = 10; // 4 Bytes 
            //user01.Permissions[0] = true; // Write 
            //user01.Permissions[1] = false; // Read 
            //user01.Permissions[2] = true; // Execute 
            //user01.Permissions[3] = false; // Delete 
            // User Data Stored in 8 Bytes 

            User user02 = new User();
            user02.id = 20;
            user02.Permission = Permissions.Write;

            User user03 = new User();
            user03.id = 30;
            user03.Permission = (Permissions)4; // Read
            user03.Permission = (Permissions)10; // Execute and Write 

            user03.Permission = (Permissions)3; // Delete And Execute 
                                                //Console.WriteLine(user03.Permission); // Delete ,Execute

            //// Add Permission Read to User 
            user03.Permission = user03.Permission ^ Permissions.Read;
            //Console.WriteLine(user03.Permission); // Delete, Execute, Read


            //// Deny Permission Read to User 
            user03.Permission = user03.Permission ^ Permissions.Read;
            //Console.WriteLine(user03.Permission); // Delete, Execute


            //// Deny All Permissions to User Except Delete
            user03.Permission = user03.Permission & Permissions.Delete;
            Console.WriteLine(user03.Permission); // Delete


            // Check is User Has Permission Execute Permission or not 
            if ((user03.Permission & Permissions.Execute) == Permissions.Execute)
                Console.WriteLine("User Has Execute Permission");
            else
                Console.WriteLine("User Hasn't Execute Permission");

            Console.WriteLine(user03.Permission); // Delete


            // Check is User Has Permission Execute Permission or not if not add it to him/her
            if ((user03.Permission & Permissions.Execute) == Permissions.Execute)
                Console.WriteLine("User Has Execute Permission");
            else
                user03.Permission = user03.Permission ^ Permissions.Execute;

            Console.WriteLine(user03.Permission); // Delete , Execute

            // Check is User Has Permission Delete Permission or not if not add it to him/her
            user03.Permission = user03.Permission | Permissions.Delete;
            Console.WriteLine(user03.Permission); // Delete , Execute

            // Check is User Has Permission Read Permission or not if not add it to him/her
            user03.Permission = user03.Permission | Permissions.Read;
            Console.WriteLine(user03.Permission); // Delete ,Execute, Read


        }
    }
}
