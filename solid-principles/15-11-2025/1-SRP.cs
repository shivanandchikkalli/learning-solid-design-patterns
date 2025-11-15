using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Principles
{
    public class InvoiceService
    {
        public void CreateInvoice() { /* logic */ }
        public void SendEmail() { /* logic */ }  // ❌ not invoice responsibility
        public void SaveToDatabase() { /* logic */ } // ❌ persistence logic
    }


    //-----------------------------------------------------------------------------------------------------------------



    public class InvoiceCreator
    {
        public void CreateInvoice() { /* logic */ }
    }

    public class EmailService
    {
        public void SendEmail() { /* logic */ }
    }

    public class InvoiceRepository
    {
        public void SaveToDatabase() { /* logic */ }
    }

}
