using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Principles
{
    public class DIPViolation
    {
        // ❌ High-level module depends on low-level module
        // ❌ No abstraction
        // ❌ Tightly coupled
        // ❌ Difficult to test
        // ❌ Difficult to maintain
        // ❌ Difficult to extend
        // ❌ Violates Dependency Inversion Principle (DIP)
        // ❌ Changes in low-level module affect high-level module
        // ❌ Hard to mock dependencies for unit testing
        //
        // i.e., if we want to change EmailSender to SmsSender, we have to modify NotificationService class.

        public class NotificationService
        {
            private EmailSender _email = new EmailSender(); // ❌ tightly coupled

            public void Send() => _email.SendEmail();

        }

        public class EmailSender
        {
            public void SendEmail()
            {

            }
        }
    }


    //------------------------------------------------------------------------


    public class DIPAdherence
    {
        public interface INotificationSender
        {
            void Send();
        }

        public class EmailSender : INotificationSender
        {
            public void Send() { }
        }

        // Now we can easily add new notification senders without modifying NotificationService
        // e.g., SmsSender, PushNotificationSender, etc.

        public class NotificationService
        {
            private readonly INotificationSender _sender;

            public NotificationService(INotificationSender sender)
            {
                _sender = sender;
            }

            public void Notify() => _sender.Send();
        }

    }
}
