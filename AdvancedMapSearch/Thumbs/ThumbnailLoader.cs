using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using AdvancedMapSearch.Core;
using BepInEx;
using UnityEngine;

namespace AdvancedMapSearch.Thumbs
{
	public static class ThumbnailLoader
	{
		public static void Init()
		{
            _customThumbDir = Path.Combine(Paths.GameRootPath, "UserData", "AdvancedMapSearch", "Thumbnails");
			if (!Directory.Exists(_customThumbDir))
			{
				Directory.CreateDirectory(_customThumbDir);
			}
			Texture2D texture2D = new Texture2D(2, 2);
			texture2D.SetPixels(new Color[]
			{
				Color.gray,
				Color.gray,
				Color.gray,
				Color.gray
			});
			texture2D.Apply();
            _thumbMissing = Sprite.Create(texture2D, new Rect(0f, 0f, 2f, 2f), new Vector2(0.5f, 0.5f));
		}

		public static Sprite GetThumbnail(MapItem info)
		{
            if (_thumbnailCache.TryGetValue(info, out Sprite result))
            {
                return result;
            }
            if (_queuedSet.Contains(info))
			{
				return _thumbMissing;
			}
            _loadQueue.Add(info);
            _queuedSet.Add(info);
			return _thumbMissing;
		}

		public static void OnUpdate()
		{
			if (_loadQueue.Count == 0)
			{
				return;
			}
			Stopwatch stopwatch = Stopwatch.StartNew();
			long num = 2L;
			while (_loadQueue.Count > 0 && stopwatch.ElapsedMilliseconds < num)
			{
				int index = _loadQueue.Count - 1;
				MapItem mapItem = _loadQueue[index];
                _loadQueue.RemoveAt(index);
                _queuedSet.Remove(mapItem);
				if (!_thumbnailCache.ContainsKey(mapItem))
				{
                    _thumbnailCache[mapItem] = LoadFromDisk(mapItem);
				}
			}
		}

		private static Sprite LoadFromDisk(MapItem info)
		{
			string path = Path.Combine(_customThumbDir, "Map_" + info.CacheID + ".png");
			if (File.Exists(path))
			{
				try
				{
					byte[] array = File.ReadAllBytes(path);
					Texture2D texture2D = new Texture2D(2, 2);
					if (ImageConversion.LoadImage(texture2D, array))
					{
						return Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f));
					}
				}
				catch
				{
				}
			}
			return _thumbMissing;
		}

		public static void UpdateSprite(MapItem info, Texture2D texture)
		{
			if (info == null || texture == null)
			{
				return;
			}
			Sprite value = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            _thumbnailCache[info] = value;
		}

		public static void Dispose()
		{
			foreach (Sprite sprite in _thumbnailCache.Values)
			{
				if (sprite != _thumbMissing && sprite.texture != null)
				{
                    Object.Destroy(sprite.texture);
				}
			}
            _thumbnailCache.Clear();
            _loadQueue.Clear();
            _queuedSet.Clear();
		}

		private static readonly Dictionary<MapItem, Sprite> _thumbnailCache = new Dictionary<MapItem, Sprite>();

		private static readonly List<MapItem> _loadQueue = new List<MapItem>();

		private static readonly HashSet<MapItem> _queuedSet = new HashSet<MapItem>();

		private static string _customThumbDir;

		private static Sprite _thumbMissing;
	}
}
