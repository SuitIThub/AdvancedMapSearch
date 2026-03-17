using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace AdvancedMapSearch.Core
{
	internal static class Utils
	{
		public static string MakeValidFileName(string text, char? replacement = '_', bool fancy = true)
		{
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			char[] array;
			if ((array = _invalids) == null)
			{
				array = _invalids = Path.GetInvalidFileNameChars();
			}
			char[] source = array;
			bool flag = false;
			foreach (char c in text)
			{
				if (source.Contains(c))
				{
					flag = true;
					char c2 = replacement.GetValueOrDefault();
					if (fancy)
					{
						if (c == '"')
						{
							c2 = '”';
						}
						else if (c == '\'')
						{
							c2 = '’';
						}
						else if (c == '/')
						{
							c2 = '⁄';
						}
					}
					if (c2 != '\0')
					{
						stringBuilder.Append(c2);
					}
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			if (stringBuilder.Length == 0)
			{
				return "_";
			}
			if (!flag)
			{
				return text;
			}
			return stringBuilder.ToString();
		}

		public static Bounds? CalculateBounds(IEnumerable<Transform> targets)
		{
			Bounds? result = null;
			foreach (Renderer renderer in targets.SelectMany(x => x.GetComponentsInChildren<Renderer>()))
			{
				if (result == null)
				{
					result = new Bounds?(renderer.bounds);
				}
				else
				{
					result.Value.Encapsulate(renderer.bounds);
				}
			}
			return result;
		}

		public static int GetStableHashCode(this string str)
		{
			int num = 5381;
			int num2 = num;
			int num3 = 0;
			while (num3 < str.Length && str[num3] != '\0')
			{
				num = (num << 5) + num ^ str[num3];
				if (num3 == str.Length - 1 || str[num3 + 1] == '\0')
				{
					break;
				}
				num2 = (num2 << 5) + num2 ^ str[num3 + 1];
				num3 += 2;
			}
			return num + num2 * 1566083941;
		}

		public static string HiraganaToKatakana(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return str;
			}
			StringBuilder stringBuilder = new StringBuilder(str.Length);
			foreach (char c in str)
			{
				if (c >= 'ぁ' && c <= 'ゖ')
				{
					stringBuilder.Append(c + '`');
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		private static char[] _invalids;
	}
}
