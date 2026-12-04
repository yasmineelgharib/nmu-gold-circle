using System;
using System.Collections.Generic;

namespace SmartGameyaWinForms.DataStructures
{
    public class CircularNode<T>
    {
        public T Data { get; set; }
        public CircularNode<T>? Next { get; set; }
        public CircularNode<T>? Previous { get; set; }

        public CircularNode(T data)
        {
            Data = data;
        }
    }

    public class CircularLinkedList<T>
    {
        private CircularNode<T>? _head;
        private CircularNode<T>? _tail;
        private CircularNode<T>? _current;

        public int Count { get; private set; }

        public T? Current => _current != null ? _current.Data : default;
        public T? NextInRotation => _current?.Next != null ? _current.Next.Data : default;

        public void AddLast(T item)
        {
            var newNode = new CircularNode<T>(item);

            if (_head == null)
            {
                _head = newNode;
                _tail = newNode;
                newNode.Next = newNode;
                newNode.Previous = newNode;
                _current = newNode;
            }
            else
            {
                newNode.Previous = _tail;
                newNode.Next = _head;
                _tail!.Next = newNode;
                _head.Previous = newNode;
                _tail = newNode;
            }

            Count++;
        }

        public T? MoveNext()
        {
            if (_current == null) return default;
            _current = _current.Next;
            return _current!.Data;
        }

        public T? MovePrevious()
        {
            if (_current == null) return default;
            _current = _current.Previous;
            return _current!.Data;
        }

        public bool SetCurrent(Predicate<T> match)
        {
            if (_head == null) return false;

            var cursor = _head;
            for (int i = 0; i < Count; i++)
            {
                if (match(cursor!.Data))
                {
                    _current = cursor;
                    return true;
                }
                cursor = cursor.Next;
            }
            return false;
        }

        public bool RemoveFirstMatch(Predicate<T> match)
        {
            if (_head == null) return false;

            var cursor = _head;
            for (int i = 0; i < Count; i++)
            {
                if (match(cursor!.Data))
                {
                    if (Count == 1)
                    {
                        _head = null;
                        _tail = null;
                        _current = null;
                    }
                    else
                    {
                        cursor.Previous!.Next = cursor.Next;
                        cursor.Next!.Previous = cursor.Previous;

                        if (cursor == _head) _head = cursor.Next;
                        if (cursor == _tail) _tail = cursor.Previous;
                        if (cursor == _current) _current = cursor.Next;
                    }

                    Count--;
                    return true;
                }
                cursor = cursor.Next;
            }
            return false;
        }

        public List<T> GetAllInOrder()
        {
            var list = new List<T>(Count);
            if (_head == null) return list;

            var cursor = _head;
            for (int i = 0; i < Count; i++)
            {
                list.Add(cursor!.Data);
                cursor = cursor.Next;
            }
            return list;
        }
    }
}
