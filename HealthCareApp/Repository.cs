using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthSystemApp
{
    // Generic repository for basic CRUD-like storage
    public class Repository<T>
    {
        private readonly List<T> items = new();

        // Add item to repository
        public void Add(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            items.Add(item);
        }

        // Return all items
        public List<T> GetAll()
        {
            // return a shallow copy so callers can't modify internal list directly
            return new List<T>(items);
        }

        // Return first item matching predicate, or null if none.
        // Uses nullability to express "not found".
        public T? GetById(Func<T, bool> predicate)
        {
            if (predicate == null) throw new ArgumentNullException(nameof(predicate));
            return items.FirstOrDefault(predicate);
        }

        // Remove the first item that matches the predicate and return true if removed
        public bool Remove(Func<T, bool> predicate)
        {
            if (predicate == null) throw new ArgumentNullException(nameof(predicate));
            var item = items.FirstOrDefault(predicate);
            if (item == null) return false;
            return items.Remove(item);
        }
    }
}
