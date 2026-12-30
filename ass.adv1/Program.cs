namespace ass.adv1;

using System;
using System.Collections.Generic;

// Q1: Generic class is a class that works with any type T.
// Why use it? Reusability + Type Safety + Performance (No Boxing).
// Q7: struct constraint means T must be a Value Type only like int, double.
// Q8: class constraint means T must be a Reference Type only.
// Q9: new() constraint means T must have a parameterless constructor to allow new T().
// Q13: default(T) returns default value: 0 for int, null for reference types.
// Q15: Covariance (out) allows using derived type where base type is expected,
// only for return types. Ex: IEnumerable<out T>.
// Q16: Contravariance (in) allows using base type where derived type
// is expected, only for input parameters. Ex: Action<in T>.
// Q17: Difference: Covariance (out) is for Output/Return, Contravariance
// (in) is for Input/Parameters.
// Q18: Static members in generics: Each closed type has its own static copy.
// Counter<int>.Count is different from Counter<string>.Count.



public class MyRepo<T> where T : IComparable<T>
{
    public T GetMax(T a, T b) { return a.CompareTo(b) > 0 ? a : b; }
}

public class Animal { }
public class Dog : Animal { }
public class Cage<T> where T : Animal { public T Animal { get; set; } }
public class Service<T> where T : class, IComparable<T>, new() { public T Create() { return new T(); } }

public class SafeList<T>
{
    private List<T> _items = new List<T>();
    public void Add(T item) { _items.Add(item); }
    public T Get(int index)
    {
        if (index < 0 || index >= _items.Count) return default(T);
        return _items[index];
    }
}

public class Counter<T> { public static int Count; }

public class Base<T> { public T Value { get; set; } }
public class IntBase : Base<int> { }
public class Derived<T> : Base<T> { }

public class Cache<TKey, TValue>
{
    private Dictionary<TKey, (TValue Value, DateTime Expiry)> _cache = new Dictionary<TKey, (TValue, DateTime)>();
    public void Add(TKey key, TValue value, TimeSpan duration) { _cache[key] = (value, DateTime.Now.Add(duration)); }
    public TValue Get(TKey key) { if (Contains(key)) return _cache[key].Value; return default(TValue); }
    public void Remove(TKey key) { _cache.Remove(key); }
    public bool Contains(TKey key)
    {
        if (!_cache.ContainsKey(key)) return false;
        if (DateTime.Now > _cache[key].Expiry) { Remove(key); return false; }
        return true;
    }
}

public class Program
{
    // Q4: 
    public static void Swap<T>(ref T a, ref T b) { T temp = a; a = b; b = temp; }

    // Q5: 
    public static T FindMax<T>(List<T> list) where T : IComparable<T>
    {
        T max = list[0];
        foreach (var item in list) if (item.CompareTo(max) > 0) max = item;
        return max;
    }

    public static void Main()
    {
        // Q2 
        var c = new Container<int>(); c.Add(10); Console.WriteLine("Container: " + c.Get());
        // Q3 
        var p = new Pair<string, int>("Ali", 20); Console.WriteLine("Pair: " + p.Key + " - " + p.Value);
        // Q4 
        int x = 1, y = 2; Swap(ref x, ref y); Console.WriteLine("Swap: " + x + " " + y);
        // Q5 
        Console.WriteLine("Max: " + FindMax(new List<int> { 1, 5, 3 }));
        // Q14 
        var s = new SafeList<string>(); s.Add("Hi"); Console.WriteLine("SafeList: " + s.Get(0) + " / " + (s.Get(5) == null ? "null" : "error"));
        // Q20 
        var cache = new Cache<string, string>(); cache.Add("k1", "v1", TimeSpan.FromMinutes(5));
        Console.WriteLine("Cache Contains: " + cache.Contains("k1") + " Value: " + cache.Get("k1"));
        // Q18 
        Counter<int>.Count = 5; Counter<string>.Count = 10;
        Console.WriteLine("Counter int: " + Counter<int>.Count + " string: " + Counter<string>.Count);
    }
}