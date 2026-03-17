using System;
using System.Collections.Generic;
using System.IO;
using BepInEx.Logging;

namespace AdvancedMapSearch.Core
{
	public class MapRecents
	{
		public MapRecents(string path, int maxCount)
		{
			_path = path;
			_maxCount = maxCount;
			Load();
		}

		public void Add(string cacheId)
		{
			if (string.IsNullOrEmpty(cacheId))
			{
				return;
			}
			_recentCacheIds.Remove(cacheId);
			_recentCacheIds.Insert(0, cacheId);
			if (_recentCacheIds.Count > _maxCount)
			{
				_recentCacheIds.RemoveRange(_maxCount, _recentCacheIds.Count - _maxCount);
			}
			Save();
		}

		public void Clear()
		{
			_recentCacheIds.Clear();
			Save();
		}

		public IEnumerable<string> GetRecentCacheIDs()
		{
			return _recentCacheIds;
		}

		private void Save()
		{
			try
			{
				File.WriteAllLines(_path, _recentCacheIds.ToArray());
			}
			catch (Exception ex)
			{
				ManualLogSource logger = AdvancedMapSearchPlugin.Logger;
				string str = "Failed to save recents: ";
				Exception ex2 = ex;
				logger.LogError(str + (ex2?.ToString()));
			}
		}

		private void Load()
		{
			if (!File.Exists(_path))
			{
				return;
			}
			try
			{
				_recentCacheIds.Clear();
				foreach (string text in File.ReadAllLines(_path))
				{
					if (!string.IsNullOrEmpty(text))
					{
						_recentCacheIds.Add(text.Trim());
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = AdvancedMapSearchPlugin.Logger;
				string str = "Failed to load recents: ";
				Exception ex2 = ex;
				logger.LogError(str + (ex2?.ToString()));
			}
		}

		private readonly string _path;

		private readonly int _maxCount;

		private readonly List<string> _recentCacheIds = new List<string>();
	}
}
