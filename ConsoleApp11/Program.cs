namespace ConsoleApp11
{
    class AlarmSystem
    {
        public event Action? AlarmStarted;

        public void StartAlarm()
        {
            Console.WriteLine("\nALARM AKTİVLƏŞDİ!");

            Console.Beep(800, 1000);
            Console.Beep(600, 1000);

            AlarmStarted?.Invoke();
        }
    }

    class SMSService
    {
        public bool IsSubscribed = false;

        public void SendSMS()
        {
            Console.WriteLine("SMS Service: SMS notification sent!");
        }
    }

    class SecurityService
    {
        public bool IsSubscribed = false;

        public void NotifySecurity()
        {
            Console.WriteLine("Security Service: Security team notified!");
        }
    }

    class FireDepartment
    {
        public bool IsSubscribed = false;

        public void NotifyFireDepartment()
        {
            Console.WriteLine("Fire Department: Fire department notified!");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            AlarmSystem alarm = new AlarmSystem();

            SMSService sms = new SMSService();
            SecurityService security = new SecurityService();
            FireDepartment fire = new FireDepartment();

            while (true)
            {
                Console.WriteLine("\n1. SMS Service");
                Console.WriteLine("2. Security Service");
                Console.WriteLine("3. Fire Department");
                Console.WriteLine("4. Alarmı işə sal");
                Console.WriteLine("0. Exit");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                Console.Clear();

                switch (choice)
                {
                    case "1":
                        if (sms.IsSubscribed)
                        {
                            alarm.AlarmStarted -= sms.SendSMS;
                            sms.IsSubscribed = false;

                            Console.WriteLine("SMS Service unsubscribed!");
                        }
                        else
                        {
                            alarm.AlarmStarted += sms.SendSMS;
                            sms.IsSubscribed = true;

                            Console.WriteLine("SMS Service subscribed!");
                        }
                        break;

                    case "2":
                        if (security.IsSubscribed)
                        {
                            alarm.AlarmStarted -= security.NotifySecurity;
                            security.IsSubscribed = false;

                            Console.WriteLine("Security Service unsubscribed!");
                        }
                        else
                        {
                            alarm.AlarmStarted += security.NotifySecurity;
                            security.IsSubscribed = true;

                            Console.WriteLine("Security Service subscribed!");
                        }
                        break;

                    case "3":
                        if (fire.IsSubscribed)
                        {
                            alarm.AlarmStarted -= fire.NotifyFireDepartment;
                            fire.IsSubscribed = false;

                            Console.WriteLine("Fire Department unsubscribed!");
                        }
                        else
                        {
                            alarm.AlarmStarted += fire.NotifyFireDepartment;
                            fire.IsSubscribed = true;

                            Console.WriteLine("Fire Department subscribed!");
                        }
                        break;

                    case "4":
                        alarm.StartAlarm();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Wrong input!");
                        break;
                }
            }
        }
    }
}
