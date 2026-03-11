namespace processvirus
{
    using System;
    using System.Diagnostics;
    using System.Threading;

    class ProcessManager
    {
        static void ShowProcesses()
        {
            Console.Clear();
            Console.WriteLine("ID\tname\t\tpriority");

            Process[] processes = Process.GetProcesses();

            foreach (Process p in processes)
            {
                try
                {
                    Console.WriteLine($"{p.Id}\t{p.ProcessName}\t\t{p.PriorityClass}");
                }
                catch
                {
                    Console.WriteLine($"{p.Id}\t{p.ProcessName}\t\twrong");
                }
            }
        }

        static void KillProcess()
        {
            Console.Write("process ID: ");
            int id = int.Parse(Console.ReadLine());

            try
            {
                Process p = Process.GetProcessById(id);
                p.Kill();
            }
            catch
            {
                Console.WriteLine("wrong");
            }
        }

        static void ChangePriority()
        {
            Console.Write("process ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.WriteLine("Select priority:");
            Console.WriteLine("1 idle");
            Console.WriteLine("2 belowNormal");
            Console.WriteLine("3 normal");
            Console.WriteLine("4 aboveNormal");
            Console.WriteLine("5 high");
            Console.WriteLine("6 realTime");

            int choice = int.Parse(Console.ReadLine());

            try
            {
                Process p = Process.GetProcessById(id);

                switch (choice)
                {
                    case 1: p.PriorityClass = ProcessPriorityClass.Idle; break;
                    case 2: p.PriorityClass = ProcessPriorityClass.BelowNormal; break;
                    case 3: p.PriorityClass = ProcessPriorityClass.Normal; break;
                    case 4: p.PriorityClass = ProcessPriorityClass.AboveNormal; break;
                    case 5: p.PriorityClass = ProcessPriorityClass.High; break;
                    case 6: p.PriorityClass = ProcessPriorityClass.RealTime; break;
                }
            }
            catch
            {
                Console.WriteLine("wrong");
            }
        }

        static void StartProcess()
        {
            Console.Write("program name: ");
            string name = Console.ReadLine();

            try
            {
                Process.Start(name);
            }
            catch
            {
                Console.WriteLine("wrong");
            }
        }

        static void Main()
        {
            while (true)
            {
                ShowProcesses();

                Console.WriteLine("\nMenu:");
                Console.WriteLine("1 Kill process");
                Console.WriteLine("2 Change priority");
                Console.WriteLine("3 Start new process");
                Console.WriteLine("4 Refresh");
                Console.WriteLine("5 Exit");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        KillProcess();
                        break;
                    case "2":
                        ChangePriority();
                        break;
                    case "3":
                        StartProcess();
                        break;
                    case "4":
                        break;
                    case "5":
                        return;
                }
                Console.ReadKey();
                Thread.Sleep(50000);
            }
        }
    }
}
