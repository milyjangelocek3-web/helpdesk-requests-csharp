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
        public static HelpdeskRequest RegisterRequest(List<HelpdeskRequest> requests, string title, string category, string priority)
        {
            HelpdeskRequest request = new HelpdeskRequest();
            request.Id = requests.Count + 1;
            request.Title = title;
            request.Category = category;
            request.Priority = priority;
            request.Status = "Open";

            requests.Add(request);
            return request;
        }

        static void Main(string[] args)
        {
            List<HelpdeskRequest> requests = new List<HelpdeskRequest>();
            Console.WriteLine("Система обработки заявок службы поддержки запущена.");
        }
    }
}
