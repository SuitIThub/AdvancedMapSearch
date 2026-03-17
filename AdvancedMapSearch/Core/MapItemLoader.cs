using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using BepInEx;
using Ionic.Zip;
using Studio;

namespace AdvancedMapSearch.Core
{
	internal static class MapItemLoader
	{
		public static List<MapItem> MapList { get; private set; } = new List<MapItem>();

		public static bool IsLoaded { get; private set; } = false;

		public static bool IsScanning { get; private set; } = false;

		public static bool NeedsUIRefresh { get; set; } = false;

		private static void ScanZipmodsInBackground()
		{
			try
			{
				IsScanning = true;
				_pathToTimestamp.Clear();
				string path = Path.Combine(Paths.GameRootPath, "mods");
				if (!Directory.Exists(path))
				{
					IsScanning = false;
				}
				else
				{
					string[] files = Directory.GetFiles(path, "*.zipmod", SearchOption.AllDirectories);
					int num = 0;
					foreach (string text in files)
					{
						try
						{
							DateTime dateTime = File.GetLastWriteTime(text);
							DateTime creationTime = File.GetCreationTime(text);
							if (creationTime > dateTime)
							{
								dateTime = creationTime;
							}
							using (ZipFile zipFile = ZipFile.Read(text))
							{
								foreach (ZipEntry zipEntry in zipFile.Entries)
								{
									string text2 = zipEntry.FileName.Replace('\\', '/');
									if (text2.StartsWith("abdata/", StringComparison.OrdinalIgnoreCase))
									{
										text2 = text2.Substring(7);
									}
									if (text2.EndsWith(".unity3d", StringComparison.OrdinalIgnoreCase) && (!_pathToTimestamp.ContainsKey(text2) || _pathToTimestamp[text2] < dateTime))
									{
										_pathToTimestamp[text2] = dateTime;
										num++;
									}
								}
							}
						}
						catch
						{
						}
					}
					AdvancedMapSearchPlugin.Logger.LogInfo(string.Format("Background scan finished: {0} zipmods, indexed {1} internal bundle paths.", files.Length, num));
					UpdateTimestamps();
					NeedsUIRefresh = true;
				}
			}
			catch (Exception ex)
			{
				AdvancedMapSearchPlugin.Logger.LogWarning("Background mod scanning failed: " + ex.Message);
			}
			finally
			{
				IsScanning = false;
			}
		}

		private static void UpdateTimestamps()
		{
			if (MapList == null)
			{
				return;
			}
			int num = 0;
			foreach (MapItem mapItem in MapList)
			{
				string key = mapItem.Bundle.Replace('\\', '/');
                if (_pathToTimestamp.TryGetValue(key, out DateTime timestamp))
                {
                    mapItem.Timestamp = timestamp;
                    num++;
                }
            }
			AdvancedMapSearchPlugin.Logger.LogInfo(string.Format("Timestamps updated for {0} maps after background scan.", num));
		}

		public static void LoadMaps()
		{
			List<MapItem> list = new List<MapItem>();
			Info instance = Singleton<Info>.Instance;
			DateTime dateTime = new DateTime(1990, 1, 1);
			if (instance != null && instance.dicMapLoadInfo != null)
			{
				foreach (KeyValuePair<int, Info.MapLoadInfo> keyValuePair in instance.dicMapLoadInfo)
				{
					try
					{
						int key = keyValuePair.Key;
						Info.MapLoadInfo value = keyValuePair.Value;
						string text = "Vanilla";
						string[] array = ((value.bundlePath != null) ? value.bundlePath.Replace('\\', '/') : "").Split(new char[]
						{
							'/'
						});
						if (array.Length > 1)
						{
							if (array[0].Equals("map", StringComparison.OrdinalIgnoreCase) || array[0].Equals("studio", StringComparison.OrdinalIgnoreCase))
							{
								text = (array.Length > 2) ? array[1] : "Vanilla";
							}
							else
							{
								text = array[0];
							}
						}
						DateTime lastWriteTime = (text == "Vanilla") ? dateTime : new DateTime(2000, 1, 1);
						list.Add(new MapItem(key, value, value.manifest, text, null, lastWriteTime));
					}
					catch (Exception ex)
					{
						AdvancedMapSearchPlugin.Logger.LogError(string.Format("Failed to load map ID {0}: {1}", keyValuePair.Key, ex.Message));
					}
				}
			}
			list.Sort((x, y) => string.Compare(x.ItemName, y.ItemName, StringComparison.Ordinal));
			MapList = list;
			IsLoaded = true;
			NeedsUIRefresh = false;
			ThreadStart start = new ThreadStart(ScanZipmodsInBackground);
			new Thread(start)
			{
				IsBackground = true
			}.Start();
			AdvancedMapSearchPlugin.Logger.LogInfo(string.Format("Map information initialized with {0} maps. Background zip scanning started.", list.Count));
		}

		private static readonly Dictionary<string, DateTime> _pathToTimestamp = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
	}
}
