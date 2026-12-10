using System;
using System.Collections.Generic;

namespace HelpdeskRequestsApp
{
    public class HelpdeskRequest
    {
        public int Id;
        public string Title;
        public string Category;
        public string Priority;
        public string Status;
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<HelpdeskRequest> requests = new List<HelpdeskRequest>();
            Console.WriteLine("Система обработки заявок службы поддержки запущена.");
        }
    }
}
