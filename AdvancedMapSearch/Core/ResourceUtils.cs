using System.IO;
using System.Reflection;
using UnityEngine;

namespace AdvancedMapSearch.Core
{
	public static class ResourceUtils
	{
		public static byte[] GetEmbeddedResource(string resourceName)
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string name = "AdvancedMapSearch.Resources." + resourceName;
			byte[] result;
			using (Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(name))
			{
				if (manifestResourceStream == null)
				{
					foreach (string text in executingAssembly.GetManifestResourceNames())
					{
						if (text.EndsWith(resourceName))
						{
							using (Stream manifestResourceStream2 = executingAssembly.GetManifestResourceStream(text))
							{
								if (manifestResourceStream2 == null)
								{
									return null;
								}
								byte[] array = new byte[manifestResourceStream2.Length];
								manifestResourceStream2.Read(array, 0, array.Length);
								return array;
							}
						}
					}
					result = null;
				}
				else
				{
					byte[] array2 = new byte[manifestResourceStream.Length];
					manifestResourceStream.Read(array2, 0, array2.Length);
					result = array2;
				}
			}
			return result;
		}

		public static Texture2D LoadTexture(this byte[] data)
		{
			if (data == null)
			{
				return null;
			}
			Texture2D texture2D = new Texture2D(2, 2);
			if (ImageConversion.LoadImage(texture2D, data))
			{
				return texture2D;
			}
			return null;
		}

		public static Sprite ToSprite(this Texture2D texture)
		{
			if (texture == null)
			{
				return null;
			}
			return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
		}
	}
}
