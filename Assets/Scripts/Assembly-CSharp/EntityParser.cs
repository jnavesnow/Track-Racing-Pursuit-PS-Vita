using System;
using System.Collections.Generic;

public class EntityParser
{
	private string entities;

	private int length;

	private int position;

	public IEnumerable<Dictionary<string, string>> Entities
	{
		get
		{
			Dictionary<string, string> dictionary;
			while ((dictionary = ReadEntity()) != null)
			{
				yield return dictionary;
			}
		}
	}

	public EntityParser(string entities)
	{
		this.entities = entities;
		length = entities.Length;
		position = 0;
	}

	private bool IsWhiteSpace(char c)
	{
		if (c != ' ' && c != '\t' && c != '\r')
		{
			return c == '\n';
		}
		return true;
	}

	private void ReadWhiteSpaces()
	{
		while (IsWhiteSpace(entities[position]))
		{
			position++;
		}
	}

	private void Expect(char c)
	{
		if (position >= length)
		{
			throw new Exception($"Expected {c} but reached end");
		}
		if (entities[position] == c)
		{
			position++;
			return;
		}
		throw new Exception($"Expected {c} at position {position}");
	}

	private void ReadUntil(char c)
	{
		while (entities[position] != c)
		{
			if (position >= length)
			{
				throw new Exception($"Expected {c} but reached end");
			}
			position++;
		}
		position++;
	}

	private string ReadValue()
	{
		ReadWhiteSpaces();
		Expect('"');
		int num = position;
		ReadUntil('"');
		int num2 = position - num - 1;
		return entities.Substring(num, num2);
	}

	public Dictionary<string, string> ReadEntity()
	{
		ReadWhiteSpaces();
		if (entities[position] != '{')
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Expect('{');
		dictionary.Add(ReadValue(), ReadValue());
		ReadWhiteSpaces();
		while (entities[position] != '}')
		{
			string key = ReadValue();
			string text = ReadValue();
			if (dictionary.ContainsKey(key))
			{
				if (dictionary[key] != text)
				{
					throw new Exception("Missdefined class");
				}
			}
			else
			{
				dictionary.Add(key, text);
			}
			ReadWhiteSpaces();
		}
		position++;
		return dictionary;
	}

	public Dictionary<string, List<Dictionary<string, string>>> ReadEntities()
	{
		Dictionary<string, List<Dictionary<string, string>>> dictionary = new Dictionary<string, List<Dictionary<string, string>>>();
		foreach (Dictionary<string, string> entity in Entities)
		{
			if (!dictionary.ContainsKey(entity["classname"]))
			{
				dictionary[entity["classname"]] = new List<Dictionary<string, string>>();
			}
			dictionary[entity["classname"]].Add(entity);
		}
		return dictionary;
	}
}
