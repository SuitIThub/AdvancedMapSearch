using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdvancedMapSearch.Core.Favorites
{
	internal sealed class MapFavorites
	{
		public string SavePath { get; }

		public MapFavorites(string savePath, bool autoSaveLoad, Action onChanged)
		{
            SavePath = savePath ?? throw new ArgumentNullException(nameof(savePath));
			if (autoSaveLoad)
			{
				_onChanged = (Action)Delegate.Combine(_onChanged, new Action(TrySave));
				TryLoad();
				return;
			}
			_onChanged = onChanged;
		}

		public bool Check(string cacheId)
		{
			return !string.IsNullOrEmpty(cacheId) && _favorites.Contains(cacheId);
		}

		public bool Remove(string cacheId)
		{
			if (_favorites.Remove(cacheId))
			{
                _onChanged?.Invoke();
                return true;
			}
			return false;
		}

		public bool Add(string cacheId)
		{
			if (_favorites.Add(cacheId))
			{
                _onChanged?.Invoke();
				return true;
			}
			return false;
		}

		public void Toggle(string cacheId)
		{
			if (Check(cacheId))
			{
				Remove(cacheId);
				return;
			}
			Add(cacheId);
		}

		public void TrySave()
		{
			try
			{
				File.WriteAllLines(SavePath, _favorites.ToArray());
			}
			catch (Exception arg)
			{
				AdvancedMapSearchPlugin.Logger.LogWarning(string.Format("Failed to save favorites: {0}", arg));
			}
		}

		public void TryLoad()
		{
			try
			{
				if (File.Exists(SavePath))
				{
					_favorites.Clear();
					foreach (string text in File.ReadAllLines(SavePath))
					{
						if (!string.IsNullOrEmpty(text))
						{
							_favorites.Add(text.Trim());
						}
					}
				}
			}
			catch (Exception arg)
			{
				AdvancedMapSearchPlugin.Logger.LogWarning(string.Format("Failed to load favorites: {0}", arg));
			}
		}

		private readonly Action _onChanged;

		private readonly HashSet<string> _favorites = new HashSet<string>();
	}
}
