using System;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using BepInEx;
using BepInEx.Logging;

namespace AdvancedMapSearch.Core.Favorites
{
	public static class FolderManager
	{
		public static FavoriteFolder Root { get; private set; }

		static FolderManager()
		{
			Load();
			if (Root == null)
			{
				Root = new FavoriteFolder("Root");
			}
		}

		public static void Save()
		{
			try
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(FavoriteFolder));
				using (FileStream fileStream = new FileStream(_savePath, FileMode.Create))
				{
					xmlSerializer.Serialize(fileStream, Root);
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = AdvancedMapSearchPlugin.Logger;
				string str = "Failed to save favorite folders: ";
				Exception ex2 = ex;
				logger.LogError(str + (ex2?.ToString()));
			}
		}

		public static void Load()
		{
			if (File.Exists(_savePath))
			{
				try
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(FavoriteFolder));
					using (FileStream fileStream = new FileStream(_savePath, FileMode.Open))
					{
						Root = (FavoriteFolder)xmlSerializer.Deserialize(fileStream);
					}
					return;
				}
				catch (Exception ex)
				{
					ManualLogSource logger = AdvancedMapSearchPlugin.Logger;
					string str = "Failed to load favorite folders: ";
					Exception ex2 = ex;
					logger.LogError(str + (ex2?.ToString()));
					Root = new FavoriteFolder("Root");
					return;
				}
			}
			Root = new FavoriteFolder("Root");
		}

		public static void AddMapToFolder(FavoriteFolder folder, string cacheId)
		{
			if (!folder.MapCacheIDs.Contains(cacheId))
			{
				folder.MapCacheIDs.Add(cacheId);
				Save();
			}
		}

		public static void RemoveMapFromFolder(FavoriteFolder folder, string cacheId)
		{
			if (folder.MapCacheIDs.Remove(cacheId))
			{
				Save();
			}
		}

		public static void CreateSubFolder(FavoriteFolder parent, string name)
		{
			string finalName = name;
			int num = 1;
			while (parent.SubFolders.Any(f => f.Name == finalName))
			{
				finalName = string.Format("{0} ({1})", name, num);
				num++;
			}
			parent.SubFolders.Add(new FavoriteFolder(finalName));
			Save();
		}

		public static void RemoveFolder(FavoriteFolder parent, FavoriteFolder toRemove)
		{
			if (parent.SubFolders.Remove(toRemove))
			{
				Save();
			}
		}

		private static readonly string _savePath = Path.Combine(Paths.CachePath, "AdvancedMapSearch_FavoriteFolders.xml");
	}
}
