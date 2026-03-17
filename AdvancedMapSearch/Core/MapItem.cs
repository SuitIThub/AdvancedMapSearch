using System;
using System.Text;
using Studio;

namespace AdvancedMapSearch.Core
{
	public sealed class MapItem
	{
		public int ID { get; }

		public string ItemName { get; private set; }

		public string GroupName { get; private set; }

		public string CategoryName { get; private set; }

		public string Bundle { get; }

		public string Asset { get; }

		public string Manifest { get; }

		public string GUID { get; }

		public string Author { get; }

		public string FileName { get; }

		public DateTime LastWriteTime { get; }

		public DateTime Timestamp { get; set; }

		public string SearchString { get; private set; }

		public bool IsFavorited { get; set; }

		public string CacheID { get; }

		public MapItem(int id, Info.MapLoadInfo studioInfo, string guid, string author, string zipmodName, DateTime lastWriteTime)
		{
			ID = id;
			Bundle = studioInfo.bundlePath;
			Asset = studioInfo.fileName;
			Manifest = studioInfo.manifest;
			GUID = guid;
			Author = author;
			FileName = zipmodName;
			LastWriteTime = lastWriteTime;
			Timestamp = lastWriteTime;
			CacheID = (Bundle ?? "").GetStableHashCode().ToString("X8") + "-" + (Asset ?? "").GetStableHashCode().ToString("X8");
			UpdateCompositeStrings(studioInfo.name);
		}

		public void UpdateCompositeStrings(string rawName)
		{
			ItemName = rawName;
			if (!string.IsNullOrEmpty(Author) && Author != "Unknown Author")
			{
				GroupName = Author;
			}
			else if (!string.IsNullOrEmpty(FileName))
			{
				GroupName = FileName;
			}
			else
			{
				GroupName = "Vanilla / Other";
			}
			CategoryName = "Maps";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ItemName).Append("\v");
			stringBuilder.Append(GroupName).Append("\v");
			if (!string.IsNullOrEmpty(Author))
			{
				stringBuilder.Append(Author).Append("\v");
			}
			if (!string.IsNullOrEmpty(FileName))
			{
				stringBuilder.Append(FileName).Append("\v");
			}
			if (!string.IsNullOrEmpty(Bundle))
			{
				stringBuilder.Append(Bundle).Append("\v");
			}
			if (!string.IsNullOrEmpty(Asset))
			{
				stringBuilder.Append(Asset).Append("\v");
			}
			SearchString = stringBuilder.ToString().ToLowerInvariant();
		}

		public void Load()
		{
			Singleton<Studio.Studio>.Instance.AddMap(ID, true, true, true);
		}
	}
}
