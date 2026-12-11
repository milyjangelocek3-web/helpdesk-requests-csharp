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
            if (requests == null) { throw new ArgumentNullException("requests"); }
            if (string.IsNullOrWhiteSpace(title)) { throw new ArgumentException("Пустое описание заявки."); }
            int maxId = 0;
            foreach (HelpdeskRequest item in requests) { if (item.Id > maxId) { maxId = item.Id; } }
            HelpdeskRequest request = new HelpdeskRequest();
            request.Id = maxId + 1;
            request.Title = title.Trim();
            request.Category = category.Trim().ToLower();
            request.Priority = priority.Trim().ToLower();
            request.Status = "Open";
            requests.Add(request);
            return request;
        }

        // Закрывает следующую открытую заявку (сначала high)
        public static bool CloseNextRequest(List<HelpdeskRequest> requests)
        {
            if (requests == null) { throw new ArgumentNullException("requests"); }
            foreach (HelpdeskRequest item in requests)
            {
                if (item.Status == "Open" && item.Priority == "high") { item.Status = "Closed"; return true; }
            }
            foreach (HelpdeskRequest item in requests)
            {
                if (item.Status == "Open") { item.Status = "Closed"; return true; }
            }
            return false;
        }

        static void Main(string[] args)
        {
            List<HelpdeskRequest> requests = new List<HelpdeskRequest>();
           Console.WriteLine("Служба технической поддержки: запуск обработки заявок.");
        }
    }
}
// CONFLICT_MASTER
// CONFLICT_BRANCH
// STATUS: master version
