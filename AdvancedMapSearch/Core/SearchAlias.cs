using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BepInEx;

namespace AdvancedMapSearch.Core
{
	public static class SearchAlias
	{
		static SearchAlias()
		{
			Reload();
		}

		public static void Reload()
		{
			_aliases.Clear();
			RegisterDefaults();
			LoadUserDictionary();
		}

		private static void RegisterDefaults()
		{
			Register(new string[]
			{
				"がっこう",
				"学校",
				"教室",
				"校舎",
				"School",
				"Class",
				"Academy",
				"Classroom"
			});
			Register(new string[]
			{
				"わしつ",
				"和室",
				"畳",
				"和風",
				"Tatami",
				"Japanese",
				"Washitsu"
			});
			Register(new string[]
			{
				"ようしつ",
				"洋室",
				"部屋",
				"Room",
				"Western"
			});
			Register(new string[]
			{
				"おんせん",
				"温泉",
				"風呂",
				"銭湯",
				"Spa",
				"Hot Spring",
				"Bath",
				"Onsen"
			});
			Register(new string[]
			{
				"ぷーる",
				"プール",
				"水泳",
				"Pool",
				"Swim"
			});
			Register(new string[]
			{
				"うみ",
				"海",
				"ビーチ",
				"海岸",
				"Sea",
				"Beach",
				"Ocean",
				"Coast",
				"Marine"
			});
			Register(new string[]
			{
				"もり",
				"森",
				"林",
				"山",
				"Forest",
				"Wood",
				"Mountain",
				"Nature"
			});
			Register(new string[]
			{
				"こうえん",
				"公園",
				"広場",
				"Park",
				"Square",
				"Plaza"
			});
			Register(new string[]
			{
				"びょういん",
				"病院",
				"診察",
				"Hospital",
				"Clinic",
				"Medical",
				"Doctor"
			});
			Register(new string[]
			{
				"じむ",
				"ジム",
				"体育館",
				"Gym",
				"Training",
				"Fitness",
				"Sports"
			});
			Register(new string[]
			{
				"といれ",
				"トイレ",
				"便所",
				"Toilet",
				"WC",
				"Restroom"
			});
			Register(new string[]
			{
				"だいどころ",
				"台所",
				"キッチン",
				"Kitchen",
				"Cooking"
			});
			Register(new string[]
			{
				"おてら",
				"寺",
				"神社",
				"Shrine",
				"Temple"
			});
			Register(new string[]
			{
				"おみせ",
				"店",
				"ショップ",
				"Shop",
				"Store",
				"Market"
			});
			Register(new string[]
			{
				"まち",
				"街",
				"街並み",
				"City",
				"Town",
				"Street"
			});
			Register(new string[]
			{
				"かべ",
				"壁",
				"Wall"
			});
            Register(new string[]
			{
				"ゆか",
				"床",
				"Floor",
				"Ground"
			});
            Register(new string[]
			{
				"かいだん",
				"階段",
				"Stairs",
				"Step",
				"Ladder"
			});
            Register(new string[]
			{
				"どあ",
				"ドア",
				"扉",
				"Door"
			});
            Register(new string[]
			{
				"まど",
				"窓",
				"Window"
			});
            Register(new string[]
			{
				"おくじょう",
				"屋上",
				"ルーフ",
				"Rooftop",
				"Roof"
			});
            Register(new string[]
			{
				"ちか",
				"地下",
				"Basement",
				"Underground"
			});
            Register(new string[]
			{
				"ろうか",
				"廊下",
				"Corridor",
				"Hallway"
			});
            Register(new string[]
			{
				"そら",
				"空",
				"青空",
				"Sky",
				"Cloud"
			});
            Register(new string[]
			{
				"よる",
				"夜",
				"夜景",
				"Night",
				"Dark"
			});
            Register(new string[]
			{
				"あめ",
				"雨",
				"Rain",
				"Shower"
			});
            Register(new string[]
			{
				"ゆき",
				"雪",
				"Snow",
				"Ice"
			});
            Register(new string[]
			{
				"みず",
				"水",
				"Water",
				"Lake",
				"River",
				"Pond"
			});
            Register(new string[]
			{
				"たいよう",
				"太陽",
				"Sun",
				"Sunny",
				"Day"
			});
            Register(new string[]
			{
				"ほし",
				"星",
				"Star",
				"Space"
			});
		}

		private static void LoadUserDictionary()
		{
			if (!File.Exists(_userDictPath))
			{
                ExportDefaultDictionary();
				return;
			}
			try
			{
				foreach (string text in File.ReadAllLines(_userDictPath, Encoding.UTF8))
				{
					if (!string.IsNullOrWhiteSpace(text))
					{
						string text2 = text.Trim();
						if (!text2.StartsWith("//") && !text2.StartsWith("#"))
						{
							string[] array2 = text2.Split(new char[]
							{
								',',
								'，',
								'\t'
							}, StringSplitOptions.RemoveEmptyEntries);
							List<string> list = new List<string>();
							string[] array3 = array2;
							for (int j = 0; j < array3.Length; j++)
							{
								string text3 = array3[j].Trim();
								if (!string.IsNullOrEmpty(text3))
								{
									list.Add(text3);
								}
							}
							if (list.Count >= 2)
							{
                                Register(list.ToArray());
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		private static void ExportDefaultDictionary()
		{
			try
			{
				string directoryName = Path.GetDirectoryName(_userDictPath);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("// Advanced Map Search - エイリアス辞書");
				stringBuilder.AppendLine("// キーワード, 同義語1, 同義語2...");
				File.WriteAllText(_userDictPath, stringBuilder.ToString(), Encoding.UTF8);
			}
			catch
			{
			}
		}

		private static void Register(params string[] words)
		{
			if (words.Length < 2)
			{
				return;
			}
			for (int i = 0; i < words.Length; i++)
			{
				string key = words[i].ToLowerInvariant();
				if (!_aliases.ContainsKey(key))
				{
                    _aliases[key] = words;
				}
				else
				{
					List<string> list = new List<string>(_aliases[key]);
					foreach (string item in words)
					{
						if (!list.Contains(item))
						{
							list.Add(item);
						}
					}
                    _aliases[key] = list.ToArray();
				}
			}
		}

		public static IEnumerable<string> GetSynonyms(string term)
		{
            if (_aliases.TryGetValue(term.ToLowerInvariant(), out string[] result))
            {
                return result;
            }
            return null;
		}

		private static readonly Dictionary<string, string[]> _aliases = new Dictionary<string, string[]>();

		private static readonly string _userDictPath = Path.Combine(Paths.GameRootPath, "UserData/AdvancedMapSearch/Synonyms.txt");
	}
}
