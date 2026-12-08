using System;
using System.Collections;
using Boo.Lang;
using Boo.Lang.Runtime;

namespace UnityScript.Lang
{
	[Serializable]
	public class Array : CollectionBase, ICoercible
	{
		[Serializable]
		public delegate int Comparison(object lhs, object rhs);

		[Serializable]
		private class ComparisonComparer : IComparer
		{
			protected Comparison _comparison;

			public ComparisonComparer(Comparison comparison)
			{
				_comparison = comparison;
			}

			public virtual int Compare(object lhs, object rhs)
			{
				return _comparison(lhs, rhs);
			}
		}

		public int length
		{
			get
			{
				return base.Count;
			}
			set
			{
				EnsureCapacity(value);
				if (value < base.Count)
				{
					base.InnerList.RemoveRange(value, checked(base.InnerList.Count - value));
				}
			}
		}

		public object this[int index]
		{
			get
			{
				return base.InnerList[index];
			}
			set
			{
				EnsureCapacity(checked(index + 1));
				base.InnerList[index] = value;
			}
		}

		public Array()
		{
		}

		public Array(int capacity)
		{
			if (capacity < 0)
			{
				throw new ArgumentException("Expected: (capacity >= 0)", "capacity");
			}
			EnsureCapacity(capacity);
		}

		public Array(IEnumerable collection)
		{
			if (collection is string)
			{
				Add(collection);
			}
			else
			{
				AddRange(collection);
			}
		}

		public Array(params object[] items)
		{
			if (items.Length == 1 && items[0] is IEnumerable)
			{
				object obj = items[0];
				if (!(obj is IEnumerable))
				{
					obj = RuntimeServices.Coerce(obj, typeof(IEnumerable));
				}
				AddRange((IEnumerable)obj);
			}
			else
			{
				AddRange(items);
			}
		}

		public static implicit operator Array(System.Array a)
		{
			if (a == null)
			{
				return null;
			}
			return new Array(a);
		}

		public void clear()
		{
			Clear();
		}

		public virtual object Coerce(Type toType)
		{
			if (toType.IsArray)
			{
				return (Array)ToBuiltin(toType.GetElementType());
			}
			return this;
		}

		public System.Array ToBuiltin(Type type)
		{
			return base.InnerList.ToArray(type);
		}

		public void Add(object value, params object[] items)
		{
			AddImpl(value, items);
		}

		public void Add(object value)
		{
			base.InnerList.Add(value);
		}

		public int Push(object value, params object[] items)
		{
			return AddImpl(value, items);
		}

		public int push(object value, params object[] items)
		{
			return AddImpl(value, items);
		}

		public int push(object value)
		{
			base.InnerList.Add(value);
			return base.InnerList.Count;
		}

		public int Push(object value)
		{
			return push(value);
		}

		public int Unshift(object value, params object[] items)
		{
			return UnshiftImpl(value, items);
		}

		public int unshift(object value, params object[] items)
		{
			return UnshiftImpl(value, items);
		}

		public void Splice(int index, int howmany, params object[] items)
		{
			SpliceImpl(index, howmany, items);
		}

		public void splice(int index, int howmany, params object[] items)
		{
			SpliceImpl(index, howmany, items);
		}

		public Array Concat(ICollection value, params object[] items)
		{
			return ConcatImpl(value, items);
		}

		public Array concat(ICollection value, params object[] items)
		{
			return ConcatImpl(value, items);
		}

		public object Pop()
		{
			int index = checked(base.InnerList.Count - 1);
			object result = base.InnerList[index];
			base.InnerList.RemoveAt(index);
			return result;
		}

		public object pop()
		{
			return Pop();
		}

		public object Shift()
		{
			int index = 0;
			object result = base.InnerList[index];
			base.InnerList.RemoveAt(0);
			return result;
		}

		public object shift()
		{
			return Shift();
		}

		public override string ToString()
		{
			return Join(",");
		}

		public string toString()
		{
			return ToString();
		}

		public Array Slice(int start, int end)
		{
			int num = NormalizeIndex(start);
			int num2 = NormalizeIndex(end);
			return new Array(base.InnerList.GetRange(num, checked(num2 - num)));
		}

		public Array Slice(int start)
		{
			return Slice(start, base.InnerList.Count);
		}

		public Array slice(int start, int end)
		{
			return Slice(start, end);
		}

		public Array slice(int start)
		{
			return Slice(start);
		}

		public Array Reverse()
		{
			base.InnerList.Reverse();
			return this;
		}

		public Array reverse()
		{
			Reverse();
			return this;
		}

		public void Sort(Comparison comparison)
		{
			base.InnerList.Sort(new ComparisonComparer(comparison));
		}

		public void sort(Comparison comparison)
		{
			Sort(comparison);
		}

		public Array Sort()
		{
			base.InnerList.Sort();
			return this;
		}

		public Array sort()
		{
			Sort();
			return this;
		}

		public string Join(string seperator)
		{
			return Builtins.join(base.InnerList, seperator);
		}

		public string join(string seperator)
		{
			return Builtins.join(base.InnerList, seperator);
		}

		public void Remove(object obj)
		{
			base.InnerList.Remove(obj);
		}

		public void remove(object obj)
		{
			Remove(obj);
		}

		public void AddRange(IEnumerable collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			IEnumerator enumerator = collection.GetEnumerator();
			while (enumerator.MoveNext())
			{
				object current = enumerator.Current;
				base.InnerList.Add(current);
			}
		}

		protected override void OnValidate(object newValue)
		{
		}

		private int AddImpl(object value, IEnumerable items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			base.InnerList.Add(value);
			IEnumerator enumerator = items.GetEnumerator();
			while (enumerator.MoveNext())
			{
				object current = enumerator.Current;
				base.InnerList.Add(current);
			}
			return base.InnerList.Count;
		}

		private int UnshiftImpl(object value, IEnumerable items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			base.InnerList.InsertRange(0, (ICollection)items);
			base.InnerList.Insert(0, value);
			return base.InnerList.Count;
		}

		private void SpliceImpl(int index, int howmany, IEnumerable items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			if (howmany != 0)
			{
				base.InnerList.RemoveRange(index, howmany);
			}
			base.InnerList.InsertRange(index, (ICollection)items);
		}

		private Array ConcatImpl(ICollection value, IEnumerable items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			Array array = new Array(base.InnerList);
			array.InnerList.AddRange(value);
			IEnumerator enumerator = items.GetEnumerator();
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				if (!(obj is ICollection))
				{
					obj = RuntimeServices.Coerce(obj, typeof(ICollection));
				}
				ICollection c = (ICollection)obj;
				array.InnerList.AddRange(c);
			}
			return array;
		}

		private void EnsureCapacity(int capacity)
		{
			if (capacity >= base.Count)
			{
				int num = 0;
				int num2 = checked(capacity - base.Count);
				if (num2 < 0)
				{
					throw new ArgumentOutOfRangeException("max");
				}
				while (num < num2)
				{
					num++;
					base.InnerList.Add(null);
				}
			}
		}

		private int NormalizeIndex(int index)
		{
			if (index >= 0)
			{
				return index;
			}
			return checked(index + base.InnerList.Count);
		}
	}
}
