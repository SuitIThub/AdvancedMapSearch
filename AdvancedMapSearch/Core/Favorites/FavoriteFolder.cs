using System.Collections.Generic;
using System.Xml.Serialization;

namespace AdvancedMapSearch.Core.Favorites
{
	public class FavoriteFolder
	{
		public string Name { get; set; }

		public List<string> MapCacheIDs { get; set; } = new List<string>();

		public List<FavoriteFolder> SubFolders { get; set; } = new List<FavoriteFolder>();

		[XmlIgnore]
		public bool IsExpanded { get; set; } = true;

		public FavoriteFolder(string name)
		{
			Name = name;
		}
	}
}
