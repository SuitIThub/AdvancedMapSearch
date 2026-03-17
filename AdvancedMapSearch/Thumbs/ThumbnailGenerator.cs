using UnityEngine;

namespace AdvancedMapSearch.Thumbs
{
	public static class ThumbnailGenerator
	{
		public static bool IsRunning { get; private set; }

		public static Texture2D CaptureFromScreen(Rect rect)
		{
			int num = (int)rect.width;
			int num2 = (int)rect.height;
			if (num < 1)
			{
				num = 1;
			}
			if (num2 < 1)
			{
				num2 = 1;
			}
			Texture2D texture2D = new Texture2D(num, num2, TextureFormat.RGB24, false);
			float num3 = Screen.height - rect.y - rect.height;
			texture2D.ReadPixels(new Rect(rect.x, num3, rect.width, rect.height), 0, 0);
			texture2D.Apply();
			return texture2D;
		}

		public static Texture2D ResizeTexture(Texture2D source, int width, int height)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0);
			RenderTexture.active = temporary;
			Graphics.Blit(source, temporary);
			Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGB24, false);
			texture2D.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
			texture2D.Apply();
			RenderTexture.active = null;
			RenderTexture.ReleaseTemporary(temporary);
			return texture2D;
		}
	}
}
