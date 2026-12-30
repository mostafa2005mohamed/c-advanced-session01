using System;
using System.Collections.Generic;
using System.Text;

namespace ass.adv1
{
    public class Container<T>
    {
        private T _value;
        public void Add(T value) { _value = value; }
        public T Get() { return _value; }
    }
}
