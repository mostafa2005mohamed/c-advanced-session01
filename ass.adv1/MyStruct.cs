using System;
using System.Collections.Generic;
using System.Text;

namespace ass.adv1
{
    public class MyStruct<T> where T : struct { public T Value { get; set; } }
}
