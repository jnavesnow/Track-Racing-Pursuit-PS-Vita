using System.Collections.Generic;
using System.IO;

namespace Boo.Lang.Runtime
{
	public class TextReaderEnumerator
	{
		public static IEnumerable<string> lines(TextReader reader)
		{
			using (reader)
			{
				string text;
				while ((text = reader.ReadLine()) != null)
				{
					yield return text;
				}
			}
		}
	}
}
