using System.Collections.Generic;
using SmartGameyaWinForms.Models;

namespace SmartGameyaWinForms.DataStructures
{
    public class EmergencyPriorityQueue
    {
        private readonly List<EmergencyRequest> _heap = new List<EmergencyRequest>();

        public int Count => _heap.Count;

        public void Enqueue(EmergencyRequest request)
        {
            _heap.Add(request);
            HeapifyUp(_heap.Count - 1);
        }

        public EmergencyRequest? Peek()
        {
            return _heap.Count > 0 ? _heap[0] : null;
        }

        public EmergencyRequest? Dequeue()
        {
            if (_heap.Count == 0) return null;

            EmergencyRequest top = _heap[0];
            int lastIndex = _heap.Count - 1;
            _heap[0] = _heap[lastIndex];
            _heap.RemoveAt(lastIndex);

            if (_heap.Count > 0)
            {
                HeapifyDown(0);
            }

            return top;
        }

        public bool RemoveByMemberId(int memberId)
        {
            int index = _heap.FindIndex(r => r.MemberId == memberId);
            if (index < 0) return false;

            int lastIndex = _heap.Count - 1;
            _heap[index] = _heap[lastIndex];
            _heap.RemoveAt(lastIndex);

            if (index < _heap.Count)
            {
                HeapifyUp(index);
                HeapifyDown(index);
            }
            return true;
        }

        public List<EmergencyRequest> GetOrderedSnapshot()
        {
            var copy = new List<EmergencyRequest>(_heap);
            copy.Sort((a, b) => ComparePriority(b, a));
            return copy;
        }

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (ComparePriority(_heap[index], _heap[parent]) > 0)
                {
                    Swap(index, parent);
                    index = parent;
                }
                else
                {
                    break;
                }
            }
        }

        private void HeapifyDown(int index)
        {
            int count = _heap.Count;
            while (true)
            {
                int left = 2 * index + 1;
                int right = 2 * index + 2;
                int largest = index;

                if (left < count && ComparePriority(_heap[left], _heap[largest]) > 0)
                    largest = left;

                if (right < count && ComparePriority(_heap[right], _heap[largest]) > 0)
                    largest = right;

                if (largest != index)
                {
                    Swap(index, largest);
                    index = largest;
                }
                else
                {
                    break;
                }
            }
        }

        private static int ComparePriority(EmergencyRequest a, EmergencyRequest b)
        {
            int urgencyCompare = a.UrgencyLevel.CompareTo(b.UrgencyLevel);
            if (urgencyCompare != 0) return urgencyCompare;
            return b.RequestedAt.CompareTo(a.RequestedAt);
        }

        private void Swap(int i, int j)
        {
            (_heap[i], _heap[j]) = (_heap[j], _heap[i]);
        }
    }
}
