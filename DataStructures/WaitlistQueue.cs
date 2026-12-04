using System.Collections.Generic;
using SmartGameyaWinForms.Models;

namespace SmartGameyaWinForms.DataStructures
{
    public class WaitlistQueue
    {
        private readonly Queue<Applicant> _queue = new Queue<Applicant>();

        public int Count => _queue.Count;

        public void Enqueue(Applicant applicant)
        {
            _queue.Enqueue(applicant);
        }

        public Applicant? Peek()
        {
            return _queue.Count > 0 ? _queue.Peek() : null;
        }

        public Applicant? Dequeue()
        {
            return _queue.Count > 0 ? _queue.Dequeue() : null;
        }

        public List<Applicant> GetAllInOrder()
        {
            return new List<Applicant>(_queue);
        }
    }
}
