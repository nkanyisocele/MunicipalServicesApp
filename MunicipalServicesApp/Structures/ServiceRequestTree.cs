using System;

namespace MunicipalServicesApp.Structures
{
    public class RequestNode
    {
        public int RequestId { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Status { get; set; }
        public string Zone { get; set; }
        public int Priority { get; set; }
        public RequestNode Left { get; set; }
        public RequestNode Right { get; set; }

        public RequestNode(int id, string desc, string category, string status, string zone, int priority)
        {
            RequestId = id;
            Description = desc;
            Category = category;
            Status = status;
            Zone = zone;
            Priority = priority;
        }
    }

    public class ServiceRequestTree
    {
        private RequestNode root;

        public void Insert(int id, string desc, string category, string status, string zone, int priority)
        {
            root = InsertRec(root, id, desc, category, status, zone, priority);
        }

        private RequestNode InsertRec(RequestNode root, int id, string desc, string category, string status, string zone, int priority)
        {
            if (root == null)
                return new RequestNode(id, desc, category, status, zone, priority);

            if (id < root.RequestId)
                root.Left = InsertRec(root.Left, id, desc, category, status, zone, priority);
            else if (id > root.RequestId)
                root.Right = InsertRec(root.Right, id, desc, category, status, zone, priority);

            return root;
        }

        public RequestNode Search(int id)
        {
            return SearchRec(root, id);
        }

        private RequestNode SearchRec(RequestNode root, int id)
        {
            if (root == null || root.RequestId == id)
                return root;

            if (id < root.RequestId)
                return SearchRec(root.Left, id);

            return SearchRec(root.Right, id);
        }
    }
}

