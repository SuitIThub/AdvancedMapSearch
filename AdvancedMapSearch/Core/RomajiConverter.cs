using System.Collections.Generic;
using System.Text;

namespace AdvancedMapSearch.Core
{
	public static class RomajiConverter
	{
		static RomajiConverter()
		{
			InitializeMap();
		}

		public static string ToHiragana(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return input;
			}
			StringBuilder stringBuilder = new StringBuilder();
			string text = input.ToLowerInvariant();
			int i = 0;
			while (i < text.Length)
			{
				if (i + 3 <= text.Length)
				{
					string key = text.Substring(i, 3);
                    if (RomajiToHiraganaMap.TryGetValue(key, out string value))
                    {
                        stringBuilder.Append(value);
                        i += 3;
                        continue;
                    }
                }
				if (i + 2 <= text.Length)
				{
					string text2 = text.Substring(i, 2);
					if (RomajiToHiraganaMap.TryGetValue(text2, out string value2))
					{
						stringBuilder.Append(value2);
						i += 2;
						continue;
					}
					if (text2[0] == text2[1] && IsConsonant(text2[0]))
					{
						stringBuilder.Append("っ");
						i++;
						continue;
					}
					if (text2[0] == 'n' && IsConsonant(text2[1]) && text2[1] != 'y')
					{
						stringBuilder.Append("ん");
						i++;
						continue;
					}
				}
				string text3 = text.Substring(i, 1);
				if (RomajiToHiraganaMap.TryGetValue(text3, out string value3))
				{
					stringBuilder.Append(value3);
					i++;
				}
				else
				{
					stringBuilder.Append(text3);
					i++;
				}
			}
			return stringBuilder.ToString();
		}

		public static string ToKatakana(string input)
		{
			return Utils.HiraganaToKatakana(ToHiragana(input));
		}

		private static bool IsConsonant(char c)
		{
			return "bcdfghjklmnpqrstvwxyz".IndexOf(c) >= 0;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00005B20 File Offset: 0x00003D20
		private static void InitializeMap()
		{
			Add("a", "あ");
			Add("i", "い");
			Add("u", "う");
			Add("e", "え");
			Add("o", "お");
			Add("ka", "か");
			Add("ki", "き");
			Add("ku", "く");
			Add("ke", "け");
			Add("ko", "こ");
			Add("sa", "さ");
			Add("si", "し");
			Add("shi", "し");
			Add("su", "す");
			Add("se", "せ");
			Add("so", "そ");
			Add("ta", "た");
			Add("ti", "ち");
			Add("chi", "ち");
			Add("tu", "つ");
			Add("tsu", "つ");
			Add("te", "て");
			Add("to", "と");
			Add("na", "な");
			Add("ni", "に");
			Add("nu", "ぬ");
			Add("ne", "ね");
			Add("no", "の");
			Add("ha", "は");
			Add("hi", "ひ");
			Add("hu", "ふ");
			Add("fu", "ふ");
			Add("he", "へ");
			Add("ho", "ほ");
			Add("ma", "ま");
			Add("mi", "み");
			Add("mu", "む");
			Add("me", "め");
			Add("mo", "も");
			Add("ya", "や");
			Add("yu", "ゆ");
			Add("yo", "よ");
			Add("ra", "ら");
			Add("ri", "り");
			Add("ru", "る");
			Add("re", "れ");
			Add("ro", "ろ");
			Add("wa", "わ");
			Add("wo", "を");
			Add("nn", "ん");
			Add("n", "ん");
			Add("ga", "が");
			Add("gi", "ぎ");
			Add("gu", "ぐ");
			Add("ge", "げ");
			Add("go", "ご");
			Add("za", "ざ");
			Add("zi", "じ");
			Add("ji", "じ");
			Add("zu", "ず");
			Add("ze", "ぜ");
			Add("zo", "ぞ");
			Add("da", "だ");
			Add("di", "ぢ");
			Add("du", "づ");
			Add("de", "で");
			Add("do", "ど");
			Add("ba", "ば");
			Add("bi", "び");
			Add("bu", "ぶ");
			Add("be", "べ");
			Add("bo", "ぼ");
			Add("pa", "ぱ");
			Add("pi", "ぴ");
			Add("pu", "ぷ");
			Add("pe", "ぺ");
			Add("po", "ぽ");
			Add("kya", "きゃ");
			Add("kyu", "きゅ");
			Add("kyo", "きょ");
			Add("sha", "しゃ");
			Add("shu", "しゅ");
			Add("sho", "しょ");
			Add("sya", "しゃ");
			Add("syu", "しゅ");
			Add("syo", "しょ");
			Add("cha", "ちゃ");
			Add("chu", "ちゅ");
			Add("cho", "ちょ");
			Add("tya", "ちゃ");
			Add("tyu", "ちゅ");
			Add("tyo", "ちょ");
			Add("nya", "にゃ");
			Add("nyu", "にゅ");
			Add("nyo", "にょ");
			Add("hya", "ひゃ");
			Add("hyu", "ひゅ");
			Add("hyo", "ひょ");
			Add("mya", "みゃ");
			Add("myu", "みゅ");
			Add("myo", "みょ");
			Add("rya", "りゃ");
			Add("ryu", "りゅ");
			Add("ryo", "りょ");
			Add("gya", "ぎゃ");
			Add("gyu", "ぎゅ");
			Add("gyo", "ぎょ");
			Add("ja", "じゃ");
			Add("ju", "じゅ");
			Add("jo", "じょ");
			Add("jya", "じゃ");
			Add("jyu", "じゅ");
			Add("jyo", "じょ");
			Add("zya", "じゃ");
			Add("zyu", "じゅ");
			Add("zyo", "じょ");
			Add("bya", "びゃ");
			Add("byu", "びゅ");
			Add("byo", "びょ");
			Add("pya", "ぴゃ");
			Add("pyu", "ぴゅ");
			Add("pyo", "ぴょ");
			Add("fa", "ふぁ");
			Add("fi", "ふぃ");
			Add("fe", "ふぇ");
			Add("fo", "ふぉ");
			Add("va", "ヴぁ");
			Add("vi", "ヴぃ");
			Add("vu", "ヴ");
			Add("ve", "ヴぇ");
			Add("vo", "ヴぉ");
			Add("-", "ー");
		}

		private static void Add(string key, string val)
		{
			if (!RomajiToHiraganaMap.ContainsKey(key))
			{
				RomajiToHiraganaMap.Add(key, val);
			}
		}

		private static readonly Dictionary<string, string> RomajiToHiraganaMap = new Dictionary<string, string>();
	}
}
