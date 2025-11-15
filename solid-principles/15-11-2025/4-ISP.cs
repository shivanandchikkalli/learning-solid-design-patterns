using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Principles
{
    // violation of ISP
    public interface IWorker
    {
        void Work();
        void Eat();
    }

    public class Robot : IWorker
    {
        public void Eat()
        {
            throw new NotImplementedException(); // Makes no sense for Robot
        }

        public void Work()
        {
            // Works
        }
    }




    // ISP Complient

    public interface IWorkable { void Work(); }
    public interface IEatable { void Eat(); }

    public class RobotFixed : IWorkable
    {
        public void Work()
        {
            // Works
        }
    }
}
