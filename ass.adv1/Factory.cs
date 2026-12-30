using System;
using System.Collections.Generic;
using System.Text;

namespace ass.adv1
{
    public class Factory<T> where T : new() { public T Create() { return new T(); } }

}
