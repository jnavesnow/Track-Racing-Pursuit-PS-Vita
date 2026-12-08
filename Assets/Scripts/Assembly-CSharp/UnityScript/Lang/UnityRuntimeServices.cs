using System;
using System.Collections;
using Boo.Lang;
using Boo.Lang.Runtime;

namespace UnityScript.Lang
{
	[Serializable]
	public class UnityRuntimeServices
	{
		[Serializable]
		public abstract class ValueTypeChange
		{
			public object Target;

			public object Value;

			public bool IsValid => Value is ValueType;

			public ValueTypeChange(object target, object value)
			{
				Target = target;
				Value = value;
			}
		}

		[Serializable]
		public class MemberValueTypeChange : ValueTypeChange
		{
			public string Member;

			public MemberValueTypeChange(object target, string member, object value)
				: base(target, value)
			{
				Member = member;
			}
		}

		[Serializable]
		public class SliceValueTypeChange : ValueTypeChange
		{
			public object Index;

			public SliceValueTypeChange(object target, object index, object value)
				: base(target, value)
			{
				Index = index;
			}
		}

		[NonSerialized]
		public static IEnumerator EmptyEnumerator;

		[NonSerialized]
		protected static Type EnumeratorType;

		[NonSerialized]
		public static readonly bool Initialized;

		static UnityRuntimeServices()
		{
			_0024static_initializer_0024();
			RuntimeServices.RegisterExtensions(typeof(Extensions));
			Initialized = true;
		}

		public static object Invoke(object target, string name, object[] args, Type scriptBaseType)
		{
			if (!Initialized)
			{
				throw new AssertionFailedException("Initialized");
			}
			object obj = RuntimeServices.Invoke(target, name, args);
			if (obj != null)
			{
				if (IsGenerator(obj))
				{
					if (target.GetType().IsSubclassOf(scriptBaseType))
					{
						if (IsStaticMethod(target.GetType(), name, args))
						{
							return obj;
						}
						return RuntimeServices.Invoke(target, "StartCoroutine_Auto", new object[1] { obj });
					}
					return obj;
				}
				return obj;
			}
			return null;
		}

		public static Type GetTypeOf(object o)
		{
			return o?.GetType();
		}

		public static bool IsGenerator(object obj)
		{
			Type type = obj.GetType();
			if (!(type == EnumeratorType) && !EnumeratorType.IsAssignableFrom(type))
			{
				return typeof(AbstractGenerator).IsAssignableFrom(type);
			}
			return true;
		}

		public static bool IsStaticMethod(Type type, string name, object[] args)
		{
			try
			{
				return type.GetMethod(name).IsStatic;
			}
			catch (Exception)
			{
				return true;
			}
		}

		public static IEnumerator GetEnumerator(object obj)
		{
			object obj2;
			if (obj == null)
			{
				obj2 = EmptyEnumerator;
			}
			else if (IsValueTypeArray(obj) || obj is Array)
			{
				object obj3 = obj;
				if (!(obj3 is IList))
				{
					obj3 = RuntimeServices.Coerce(obj3, typeof(IList));
				}
				obj2 = new ListUpdateableEnumerator((IList)obj3);
			}
			else
			{
				IEnumerable enumerable = obj as IEnumerable;
			IEnumerator enumerator = obj as IEnumerator;
		obj2 = (enumerable != null) ? enumerable.GetEnumerator() : ((enumerator != null) ? enumerator : RuntimeServices.GetEnumerable(obj).GetEnumerator());
			}
			return (IEnumerator)obj2;
		}

		public static void Update(IEnumerator e, object newValue)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			if (e is ListUpdateableEnumerator)
			{
				((ListUpdateableEnumerator)e).Update(newValue);
			}
		}

		public static bool IsValueTypeArray(object obj)
		{
			if (obj is System.Array)
			{
				return obj.GetType().GetElementType().IsValueType;
			}
			return false;
		}

		public static void PropagateValueTypeChanges(ValueTypeChange[] changes)
		{
		}

		private static void _0024static_initializer_0024()
		{
			EmptyEnumerator = new object[0].GetEnumerator();
			EnumeratorType = typeof(IEnumerator);
		}
	}
}
