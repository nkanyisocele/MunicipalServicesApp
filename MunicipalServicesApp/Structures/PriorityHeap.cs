using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.Structures
{
    public class PriorityHeap
    {
        private List<RequestNode> heap = new List<RequestNode>();

        public int Count => heap.Count;

        public void Insert(RequestNode node)
        {
            heap.Add(node);
            UpHeap(heap.Count - 1);
        }

        public RequestNode ExtractMax()
        {
            if (heap.Count == 0) return null;

            RequestNode maxNode = heap[0];
            int lastIndex = heap.Count - 1;
            heap[0] = heap[lastIndex];
            heap.RemoveAt(lastIndex);

            if (heap.Count > 0)
                DownHeap(0);

            return maxNode;
        }

        public List<RequestNode> GetAllSortedRequests()
        {
            // Temporary copy to extract items without clearing the original heap
            List<RequestNode> tempHeap = new List<RequestNode>(heap);
            PriorityHeap tempPriorityHeap = new PriorityHeap { heap = tempHeap };
            List<RequestNode> sortedList = new List<RequestNode>();

            while (tempPriorityHeap.Count > 0)
            {
                sortedList.Add(tempPriorityHeap.ExtractMax());
            }

            return sortedList;
        }

        private void UpHeap(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (heap[index].Priority <= heap[parent].Priority) break;

                Swap(index, parent);
                index = parent;
            }
        }

        private void DownHeap(int index)
        {
            int lastIndex = heap.Count - 1;
            while (true)
            {
                int leftChild = 2 * index + 1;
                int rightChild = 2 * index + 2;
                int largest = index;

                if (leftChild <= lastIndex && heap[leftChild].Priority > heap[largest].Priority)
                    largest = leftChild;

                if (rightChild <= lastIndex && heap[rightChild].Priority > heap[largest].Priority)
                    largest = rightChild;

                if (largest == index) break;

                Swap(index, largest);
                index = largest;
            }
        }

        private void Swap(int i, int j)
        {
            RequestNode temp = heap[i];
            heap[i] = heap[j];
            heap[j] = temp;
        }
    }
}

