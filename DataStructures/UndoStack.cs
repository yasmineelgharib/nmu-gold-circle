using System.Collections.Generic;
using SmartGameyaWinForms.Models;

namespace SmartGameyaWinForms.DataStructures
{
    public class UndoStack
    {
        private readonly Stack<ActionLog> _stack = new Stack<ActionLog>();

        public int Count => _stack.Count;

        public void Push(ActionLog log)
        {
            _stack.Push(log);
        }

        public ActionLog? Peek()
        {
            return _stack.Count > 0 ? _stack.Peek() : null;
        }

        public ActionLog? Pop()
        {
            return _stack.Count > 0 ? _stack.Pop() : null;
        }

        public List<ActionLog> GetAllRecentFirst()
        {
            return new List<ActionLog>(_stack);
        }
    }
}
