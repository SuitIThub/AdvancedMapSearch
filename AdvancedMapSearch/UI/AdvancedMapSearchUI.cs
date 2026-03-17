using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AdvancedMapSearch.Core;
using AdvancedMapSearch.Core.Favorites;
using AdvancedMapSearch.Thumbs;
using BepInEx;
using BepInEx.Logging;
using UnityEngine;

namespace AdvancedMapSearch.UI
{
	public class AdvancedMapSearchUI : MonoBehaviour
	{
		public bool IsTakingScreenshot { get; set; }

		public void InitWindowRect()
		{
			_windowRect = new Rect(AdvancedMapSearchPlugin.WindowX.Value, AdvancedMapSearchPlugin.WindowY.Value, AdvancedMapSearchPlugin.WindowW.Value, AdvancedMapSearchPlugin.WindowH.Value);
			if (_windowRect.width < 100f)
			{
				_windowRect.width = 1000f;
			}
			if (_windowRect.height < 100f)
			{
				_windowRect.height = 700f;
			}
			_lastWindowPos = new Vector2(_windowRect.x, _windowRect.y);
			_lastWindowSize = new Vector2(_windowRect.width, _windowRect.height);
			_isInitialized = true;
		}

		private void Start()
		{
            _expandTexture = ResourceUtils.GetEmbeddedResource("expand.png").LoadTexture();
            _collapseTexture = ResourceUtils.GetEmbeddedResource("collapse.png").LoadTexture();
            _resizeTexture = ResourceUtils.GetEmbeddedResource("resize.png").LoadTexture();
			if (!_isInitialized)
			{
				InitWindowRect();
			}
            StartCoroutine(InitDataRoutine());
		}

		private void OnDestroy()
		{
			SaveWindowConfig();
		}

		private void OnDisable()
		{
			SaveWindowConfig();
			_showContextMenu = false;
			_showFolderMenu = false;
			_showInputPopup = false;
		}

		private void SaveWindowConfig()
		{
			if (!_isInitialized)
			{
				return;
			}
			if (_windowRect.width > 100f && _windowRect.height > 100f)
			{
				AdvancedMapSearchPlugin.WindowX.Value = _windowRect.x;
				AdvancedMapSearchPlugin.WindowY.Value = _windowRect.y;
				AdvancedMapSearchPlugin.WindowW.Value = _windowRect.width;
				AdvancedMapSearchPlugin.WindowH.Value = _windowRect.height;
				AdvancedMapSearchPlugin.Instance.Config.Save();
			}
		}

		private IEnumerator InitDataRoutine()
		{
			while (!MapItemLoader.IsLoaded)
			{
				yield return new WaitForSeconds(1f);
			}
			RefreshList();
			yield break;
		}

		public void RefreshList()
		{
			if (!MapItemLoader.IsLoaded)
			{
				return;
			}
			AdvancedMapSearchPlugin plugin = AdvancedMapSearchPlugin.Instance;
			IEnumerable<MapItem> source = MapItemLoader.MapList;
			if (_currentTab == Tab.Favorites)
			{
				if (_selectedFolder == null)
				{
					source = from x in source
					where plugin.Favorites.Check(x.CacheID)
					select x;
				}
				else
				{
					HashSet<string> ids = new HashSet<string>(_selectedFolder.MapCacheIDs);
					source = from x in source
					where ids.Contains(x.CacheID)
					select x;
				}
			}
			else if (_currentTab == Tab.History)
			{
				List<string> list = plugin.Recents.GetRecentCacheIDs().ToList();
				Dictionary<string, MapItem> dictionary = MapItemLoader.MapList.ToDictionary(x => x.CacheID);
				List<MapItem> list2 = new List<MapItem>();
				foreach (string key in list)
				{
                    if (dictionary.TryGetValue(key, out MapItem item2))
                    {
                        list2.Add(item2);
                    }
                }
				source = list2;
			}
			if (!string.IsNullOrEmpty(_searchText))
			{
				string[] terms = _searchText.ToLowerInvariant().Split(new char[]
				{
					' ',
					'\u3000'
				}, StringSplitOptions.RemoveEmptyEntries);
				source = source.Where(item =>
				{
					foreach (string term in terms)
					{
						bool match = false;
						string katakana = Utils.HiraganaToKatakana(term);
						if (item.SearchString.Contains(katakana))
						{
							match = true;
						}
						else
						{
							string hira = RomajiConverter.ToHiragana(term);
							string hiraToKata = Utils.HiraganaToKatakana(hira);
							if (hiraToKata != katakana && item.SearchString.Contains(hiraToKata))
							{
								match = true;
							}
							else
							{
								IEnumerable<string> synonyms = SearchAlias.GetSynonyms(term);
								if (synonyms != null && synonyms.Any(s => item.SearchString.Contains(s.ToLowerInvariant())))
								{
									match = true;
								}
								else if (hiraToKata != katakana)
								{
									IEnumerable<string> synonyms2 = SearchAlias.GetSynonyms(hira);
									if (synonyms2 != null && synonyms2.Any(s => item.SearchString.Contains(s.ToLowerInvariant())))
									{
										match = true;
									}
								}
							}
						}

						if (!match)
						{
							return false;
						}
					}

					return true;
				});
			}
			if (_currentTab == Tab.Newest)
			{
				_filteredList = (from x in source
				where x.GroupName != "Vanilla"
				orderby x.Timestamp descending, x.ItemName
				select x).Take(AdvancedMapSearchPlugin.NewestItemsCount.Value).ToList();
				return;
			}
			if (_currentTab == Tab.History)
			{
				_filteredList = source.ToList();
				return;
			}
			_filteredList = (from x in source
			orderby x.ItemName
			select x).ToList();
		}

		private void InitStyles()
		{
			if (_stylesInited)
			{
				return;
			}
			float value = AdvancedMapSearchPlugin.FontSizeScale.Value;
			_headerStyle = new GUIStyle(GUI.skin.label)
			{
				fontSize = (int)(18f * value),
				fontStyle = FontStyle.Bold,
				alignment = TextAnchor.UpperLeft
			};
			_itemButtonStyle = new GUIStyle(GUI.skin.button)
			{
				padding = new RectOffset(2, 2, 2, 2)
			};
			_itemNameStyle = new GUIStyle(GUI.skin.label)
			{
				fontSize = (int)(14f * value),
				alignment = TextAnchor.UpperCenter,
				wordWrap = true,
				clipping = TextClipping.Clip
			};
            _navButtonStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.UpperLeft,
                fontSize = (int)(16f * value),
                padding = new RectOffset(5, 5, 5, 5),
                margin = new RectOffset(2, 2, 2, 2),
                clipping = TextClipping.Clip,
                hover = GUI.skin.button.hover,
                active = GUI.skin.button.active
            };
            _navButtonStyle.hover.textColor = Color.white;
			_navButtonStyle.active.textColor = Color.cyan;
			_navSelectedStyle = new GUIStyle(_navButtonStyle);
			_navSelectedStyle.normal.textColor = Color.yellow;
			_navSelectedStyle.fontStyle = FontStyle.Bold;
			_navIconButtonStyle = new GUIStyle(GUI.skin.button)
			{
				padding = new RectOffset(2, 2, 2, 2)
			};
			_folderStyle = new GUIStyle(_navButtonStyle);
			_searchLabelStyle = new GUIStyle(GUI.skin.label)
			{
				fontSize = (int)(20f * value),
				alignment = TextAnchor.UpperLeft
			};
			_searchFieldStyle = new GUIStyle(GUI.skin.textField)
			{
				fontSize = (int)(20f * value),
				alignment = TextAnchor.UpperLeft
			};
			_contextMenuStyle = new GUIStyle(GUI.skin.button)
			{
				fontSize = (int)(16f * value),
				alignment = TextAnchor.UpperLeft,
				margin = new RectOffset(2, 2, 2, 2)
			};
			_stylesInited = true;
		}

		private void OnGUI()
		{
			if (IsTakingScreenshot)
			{
				return;
			}
			if (MapItemLoader.NeedsUIRefresh)
			{
				MapItemLoader.NeedsUIRefresh = false;
				RefreshList();
			}
			if (_isCaptureMode)
			{
				if (!_isCapturing)
				{
					DrawCaptureOverlay();
				}
				return;
			}
			InitStyles();
			float value = AdvancedMapSearchPlugin.InterfaceScale.Value;
			Matrix4x4 matrix = GUI.matrix;
			if (value != 1f)
			{
				GUI.matrix = Matrix4x4.Scale(new Vector3(value, value, 1f));
			}
			Rect rect = new Rect(_windowRect.x * value, _windowRect.y * value, _windowRect.width * value, _windowRect.height * value);
			Vector2 vector = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
			// _isMouseOverWindow = rect.Contains(vector) || _isResizing;
			try
			{
				_windowRect = GUILayout.Window(88890, _windowRect, new GUI.WindowFunction(DrawWindow), "Advanced Map Search", new GUILayoutOption[]
				{
					GUILayout.MinHeight(400f)
				});
				if (Event.current.type == EventType.Repaint && (_lastWindowPos != new Vector2(_windowRect.x, _windowRect.y) || _lastWindowSize != new Vector2(_windowRect.width, _windowRect.height)))
				{
					_lastWindowPos = new Vector2(_windowRect.x, _windowRect.y);
					_lastWindowSize = new Vector2(_windowRect.width, _windowRect.height);
					SaveWindowConfig();
				}
			}
			catch (Exception ex)
			{
				if (Event.current.type == EventType.Repaint)
				{
					ManualLogSource logger = AdvancedMapSearchPlugin.Logger;
					string str = "GUI Error: ";
					Exception ex2 = ex;
					logger.LogError(str + (ex2?.ToString()));
				}
			}
			if (rect.Contains(vector))
			{
				Input.ResetInputAxes();
			}
			if (_showContextMenu)
			{
				DrawPopup(88891, ref _contextMenuRect, new GUI.WindowFunction(DrawContextMenu), "Actions", 250f);
			}
			if (_showFolderMenu)
			{
				DrawPopup(88892, ref _folderMenuRect, new GUI.WindowFunction(DrawFolderContextMenu), "Folder Actions", 200f);
			}
			if (_showInputPopup)
			{
				DrawPopup(88893, ref _popupRect, new GUI.WindowFunction(DrawInputPopup), _inputPopupTitle, 350f);
			}
			if (_showFolderSelector)
			{
				DrawPopup(88894, ref _folderSelectorRect, new GUI.WindowFunction(DrawFolderSelector), "Select Folder", 400f);
			}
			HandleResize(value);
			GUI.matrix = matrix;
		}

		private void DrawPopup(int id, ref Rect rect, GUI.WindowFunction func, string title, float width)
		{
			if (rect.width < 10f)
			{
				rect.width = width;
			}
			rect = GUILayout.Window(id, rect, func, title, new GUILayoutOption[]
			{
				GUILayout.Width(width)
			});
			GUI.BringWindowToFront(id);
			if (Event.current.type == EventType.MouseDown && !rect.Contains(Event.current.mousePosition))
			{
				if (id == 88891)
				{
					_showContextMenu = false;
				}
				if (id == 88892)
				{
					_showFolderMenu = false;
				}
			}
			Rect rect2 = new Rect(rect.x * AdvancedMapSearchPlugin.InterfaceScale.Value, rect.y * AdvancedMapSearchPlugin.InterfaceScale.Value, rect.width * AdvancedMapSearchPlugin.InterfaceScale.Value, rect.height * AdvancedMapSearchPlugin.InterfaceScale.Value);
			if (rect2.Contains(new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y)))
			{
				Input.ResetInputAxes();
			}
		}

		private void DrawWindow(int id)
		{
			GUI.DragWindow(new Rect(0f, 0f, _windowRect.width, 30f));
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("Search:", _searchLabelStyle, new GUILayoutOption[]
			{
				GUILayout.Width(80f)
			});
			GUI.SetNextControlName("MapSearchField");
			string text = GUILayout.TextField(_searchText, _searchFieldStyle, new GUILayoutOption[]
			{
				GUILayout.Width(300f),
				GUILayout.Height(35f)
			});
			if (text != _searchText)
			{
				_searchText = text;
				RefreshList();
			}
			if (!string.IsNullOrEmpty(_searchText) && GUILayout.Button("x", new GUILayoutOption[]
			{
				GUILayout.Width(30f),
				GUILayout.Height(35f)
			}))
			{
				_searchText = "";
				RefreshList();
			}
			GUILayout.Space(20f);
			int num = GUILayout.Toolbar((int)_currentTab, _tabNames, new GUILayoutOption[]
			{
				GUILayout.Height(40f),
				GUILayout.ExpandWidth(true)
			});
			if (num != (int)_currentTab)
			{
				_currentTab = (Tab)num;
				_searchText = "";
				RefreshList();
			}
			GUILayout.Space(10f);
			if (GUILayout.Button("X", new GUILayoutOption[]
			{
				GUILayout.Width(40f),
				GUILayout.Height(40f)
			}))
			{
                OnCloseRequest?.Invoke();
            }
			GUILayout.EndHorizontal();
			GUILayout.Label(GetBreadcrumbText(), new GUIStyle(GUI.skin.label)
			{
				alignment = TextAnchor.UpperLeft,
				fontStyle = FontStyle.Bold,
				fontSize = 16
			}, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (_currentTab == Tab.Favorites)
			{
				DrawSideBar();
			}
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			_scrollPosRight = GUILayout.BeginScrollView(_scrollPosRight, GUI.skin.box);
			if (_currentTab == Tab.History && _filteredList.Count > 0 && GUILayout.Button("Clear History", new GUILayoutOption[]
			{
				GUILayout.Width(150f)
			}))
			{
				AdvancedMapSearchPlugin.Instance.Recents.Clear();
				RefreshList();
			}
			DrawItemGrid();
			GUILayout.EndScrollView();
			GUILayout.EndVertical();
			GUILayout.EndHorizontal();
			GUI.DrawTexture(new Rect(_windowRect.width - 15f, _windowRect.height - 15f, 15f, 15f), _resizeTexture, 0);
		}

		private void DrawSideBar()
		{
			GUILayout.BeginVertical(new GUILayoutOption[]
			{
				GUILayout.Width(220f)
			});
			_scrollPosLeft = GUILayout.BeginScrollView(_scrollPosLeft, GUI.skin.box, new GUILayoutOption[]
			{
				GUILayout.ExpandHeight(true)
			});
			if (GUILayout.Button("[ All Favorites ]", (_selectedFolder == null) ? _navSelectedStyle : _navButtonStyle, Array.Empty<GUILayoutOption>()))
			{
				_selectedFolder = null;
				RefreshList();
			}
			GUILayout.Space(10f);
			DrawFolderTree(Core.Favorites.FolderManager.Root, 0);
			GUILayout.FlexibleSpace();
			if (GUILayout.Button("+ New Root Folder", Array.Empty<GUILayoutOption>()))
			{
				ShowInputPopup("New Root Folder", "New Folder", delegate(string n)
				{
                    Core.Favorites.FolderManager.CreateSubFolder(Core.Favorites.FolderManager.Root, n);
					RefreshList();
				});
			}
			GUILayout.EndScrollView();
			GUILayout.EndVertical();
		}

		private void DrawFolderTree(FavoriteFolder folder, int indent)
		{
			if (folder == Core.Favorites.FolderManager.Root)
			{
				foreach (FavoriteFolder folder2 in folder.SubFolders)
				{
					DrawFolderTree(folder2, indent);
				}
				return;
			}
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Space(indent * 15);
			if (GUILayout.Button(folder.IsExpanded ? _collapseTexture : _expandTexture, _navIconButtonStyle, new GUILayoutOption[]
			{
				GUILayout.Width(20f),
				GUILayout.Height(20f)
			}))
			{
				folder.IsExpanded = !folder.IsExpanded;
			}
			string text = folder.Name;
			GUIContent guicontent = new GUIContent(text);
			GUIStyle guistyle = (folder == _selectedFolder) ? _navSelectedStyle : _folderStyle;
			float num = 220f - indent * 15f - 20f - 10f;
			while (text.Length != 0 && guistyle.CalcSize(guicontent).x > num)
			{
				guicontent.text = (text = text.Remove(text.Length - 1)) + "...";
			}
			GUILayout.Label(guicontent, guistyle, new GUILayoutOption[]
			{
				GUILayout.ExpandWidth(true)
			});
			Rect lastRect = GUILayoutUtility.GetLastRect();
			if (Event.current.type == EventType.MouseDown && lastRect.Contains(Event.current.mousePosition))
			{
				if (Event.current.button == 0)
				{
					_selectedFolder = folder;
					_searchText = "";
					RefreshList();
					Event.current.Use();
				}
				else if (Event.current.button == 1)
				{
					_folderMenuTarget = folder;
					_showFolderMenu = true;
					Vector2 vector = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
					_folderMenuRect = new Rect(vector.x, vector.y, 0f, 0f);
					GUI.BringWindowToFront(88892);
					GUI.FocusWindow(88892);
					Event.current.Use();
				}
			}
			GUILayout.EndHorizontal();
			if (folder.IsExpanded)
			{
				foreach (FavoriteFolder folder3 in folder.SubFolders)
				{
					DrawFolderTree(folder3, indent + 1);
				}
			}
		}

		private FavoriteFolder FindParentFolder(FavoriteFolder current, FavoriteFolder target)
		{
			if (current.SubFolders.Contains(target))
			{
				return current;
			}
			foreach (FavoriteFolder current2 in current.SubFolders)
			{
				FavoriteFolder favoriteFolder = FindParentFolder(current2, target);
				if (favoriteFolder != null)
				{
					return favoriteFolder;
				}
			}
			return null;
		}

		private string GetBreadcrumbText()
		{
			string text = _tabNames[(int)_currentTab];
			if (_currentTab == Tab.Favorites && _selectedFolder != null)
			{
				text = text + " > " + _selectedFolder.Name;
			}
			if (!string.IsNullOrEmpty(_searchText))
			{
				return string.Format("{0} Search: \"{1}\" ({2})", text, _searchText, _filteredList.Count);
			}
			return string.Format("{0} ({1})", text, _filteredList.Count);
		}

		private void DrawItemGrid()
		{
			if (_filteredList.Count == 0)
			{
				GUILayout.Label("No maps found.", Array.Empty<GUILayoutOption>());
				return;
			}
			float num = 300f;
			float num2 = 170f;
			float num3 = 55f;
			float num4 = 10f;
			float num5 = num2 + num3;
			float num6 = _windowRect.width - ((_currentTab == Tab.Favorites) ? 270 : 50);
			if (num6 < num)
			{
				num6 = num + num4;
			}
			int num7 = Mathf.Max(1, Mathf.FloorToInt(num6 / (num + num4)));
			int count = _filteredList.Count;
			int num8 = Mathf.CeilToInt(count / num7);
			Rect rect = GUILayoutUtility.GetRect(num6, num8 * (num5 + num4));
			int num9 = Mathf.FloorToInt(_scrollPosRight.y / (num5 + num4));
			int num10 = Mathf.Min(num8, num9 + Mathf.CeilToInt((_windowRect.height - 120f) / (num5 + num4)) + 2);
			for (int i = num9; i < num10; i++)
			{
				for (int j = 0; j < num7; j++)
				{
					int num11 = i * num7 + j;
					if (num11 >= count)
					{
						break;
					}
					MapItem item = _filteredList[num11];
					Rect r = new Rect(rect.x + j * (num + num4), rect.y + i * (num5 + num4), num, num5);
					DrawGridItem(item, r, num, num2, num3);
				}
			}
		}

		private void DrawGridItem(MapItem item, Rect r, float w, float h, float th)
		{
			Rect rect = new Rect(r.x, r.y, w, h);
			GUI.Box(rect, "");
			Sprite thumbnail = ThumbnailLoader.GetThumbnail(item);
			GUIContent guicontent = new GUIContent(thumbnail ? thumbnail.texture : null);
			if (guicontent.image == null)
			{
				guicontent.text = "No Image";
			}
			if (GUI.Button(rect, guicontent, _itemButtonStyle))
			{
				if (Event.current.button == 0)
				{
					AdvancedMapSearchPlugin.Instance.LoadMap(item);
				}
				else if (Event.current.button == 1)
				{
					_contextMenuTarget = item;
					_showContextMenu = true;
					_contextMenuScroll = Vector2.zero;
					Vector2 vector = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
					float num = 350f;
					float num2 = vector.y;
					if (num2 + num > Screen.height)
					{
						num2 = Screen.height - num - 10f;
					}
					_contextMenuRect = new Rect(vector.x, num2, 250f, 0f);
					GUI.BringWindowToFront(88891);
					GUI.FocusWindow(88891);
					Event.current.Use();
				}
			}
			if (AdvancedMapSearchPlugin.Instance.Favorites.Check(item.CacheID))
			{
				GUI.Label(new Rect(rect.x + 5f, rect.y + 5f, 35f, 35f), "★", _headerStyle);
			}
			int no = Singleton<Studio.Studio>.Instance.sceneInfo.mapInfo.no;
			if (item.ID == no)
			{
				float num3 = 4f;
				GUI.color = Color.yellow;
				GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, num3), Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(rect.x, rect.y + rect.height - num3, rect.width, num3), Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(rect.x, rect.y, num3, rect.height), Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(rect.x + rect.width - num3, rect.y, num3, rect.height), Texture2D.whiteTexture);
				GUI.color = Color.white;
				GUIStyle guistyle = new GUIStyle(_headerStyle)
				{
					fontSize = 16
				};
				guistyle.normal.textColor = Color.yellow;
				GUI.Label(new Rect(rect.x + w - 50f, rect.y + 5f, 45f, 25f), "NOW", guistyle);
			}
			else if ((DateTime.Now - item.LastWriteTime).TotalDays < 3.0)
			{
				GUIStyle guistyle2 = new GUIStyle(_headerStyle)
				{
					fontSize = 16
				};
				guistyle2.normal.textColor = Color.red;
				GUI.Label(new Rect(rect.x + w - 50f, rect.y + 5f, 45f, 25f), "NEW", guistyle2);
			}
			GUI.Label(new Rect(r.x, r.y + h + 2f, w, th), item.ItemName, _itemNameStyle);
		}

		private void DrawContextMenu(int id)
		{
			GUI.DragWindow(new Rect(0f, 0f, 10000f, 30f));
			if (_contextMenuTarget != null)
			{
				GUILayout.Label(_contextMenuTarget.ItemName, _headerStyle, Array.Empty<GUILayoutOption>());
				if (GUILayout.Button("Toggle Favorite", _contextMenuStyle, Array.Empty<GUILayoutOption>()))
				{
					AdvancedMapSearchPlugin.Instance.Favorites.Toggle(_contextMenuTarget.CacheID);
					_showContextMenu = false;
				}
				if (_currentTab == Tab.Favorites)
				{
					FavoriteFolder favoriteFolder = _selectedFolder ?? Core.Favorites.FolderManager.Root;
					if (GUILayout.Button("Remove from '" + favoriteFolder.Name + "'", _contextMenuStyle, Array.Empty<GUILayoutOption>()))
					{
                        Core.Favorites.FolderManager.RemoveMapFromFolder(favoriteFolder, _contextMenuTarget.CacheID);
						RefreshList();
						_showContextMenu = false;
					}
				}
				GUILayout.Space(5f);
				GUILayout.Label("Add to Folder:", Array.Empty<GUILayoutOption>());
				_contextMenuScroll = GUILayout.BeginScrollView(_contextMenuScroll, new GUILayoutOption[]
				{
					GUILayout.Height(150f)
				});
				DrawFolderMenuRecursive(Core.Favorites.FolderManager.Root, 0);
				GUILayout.EndScrollView();
				GUILayout.Space(5f);
				if (GUILayout.Button("Capture Thumbnail", _contextMenuStyle, Array.Empty<GUILayoutOption>()))
				{
                    StartCoroutine(CaptureThumbnailRoutine(_contextMenuTarget));
					_showContextMenu = false;
				}
				if (GUILayout.Button("Close", _contextMenuStyle, Array.Empty<GUILayoutOption>()))
				{
					_showContextMenu = false;
				}
			}
		}

		private void DrawFolderMenuRecursive(FavoriteFolder folder, int indent)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Space(indent * 10);
			if (GUILayout.Button(folder.Name, _contextMenuStyle, new GUILayoutOption[]
			{
				GUILayout.Height(25f)
			}))
			{
                Core.Favorites.FolderManager.AddMapToFolder(folder, _contextMenuTarget.CacheID);
				AdvancedMapSearchPlugin.Instance.Favorites.Add(_contextMenuTarget.CacheID);
				_showContextMenu = false;
			}
			GUILayout.EndHorizontal();
			foreach (FavoriteFolder folder2 in folder.SubFolders)
			{
				DrawFolderMenuRecursive(folder2, indent + 1);
			}
		}

		private void DrawFolderContextMenu(int id)
		{
			if (_folderMenuTarget == null)
			{
				_showFolderMenu = false;
				return;
			}
			if (GUILayout.Button("Create Subfolder", _contextMenuStyle, Array.Empty<GUILayoutOption>()))
			{
				_showFolderMenu = false;
				ShowInputPopup("New Folder Name", "New Folder", delegate(string name)
				{
                    Core.Favorites.FolderManager.CreateSubFolder(_folderMenuTarget, name);
					RefreshList();
				});
			}
			if (_folderMenuTarget != Core.Favorites.FolderManager.Root)
			{
				if (GUILayout.Button("Rename", _contextMenuStyle, Array.Empty<GUILayoutOption>()))
				{
					_showFolderMenu = false;
					ShowInputPopup("Rename Folder", _folderMenuTarget.Name, delegate(string name)
					{
						_folderMenuTarget.Name = name;
                        Core.Favorites.FolderManager.Save();
						RefreshList();
					});
				}
				if (GUILayout.Button("Delete", _contextMenuStyle, Array.Empty<GUILayoutOption>()))
				{
					FavoriteFolder favoriteFolder = FindParentFolder(Core.Favorites.FolderManager.Root, _folderMenuTarget);
					if (favoriteFolder != null)
					{
                        Core.Favorites.FolderManager.RemoveFolder(favoriteFolder, _folderMenuTarget);
						if (_selectedFolder == _folderMenuTarget)
						{
							_selectedFolder = null;
						}
						RefreshList();
					}
					_showFolderMenu = false;
				}
			}
			if (GUILayout.Button("Cancel", _contextMenuStyle, Array.Empty<GUILayoutOption>()))
			{
				_showFolderMenu = false;
			}
		}

		private void DrawInputPopup(int id)
		{
			GUILayout.Space(10f);
			Event current = Event.current;
			bool flag = current.type == EventType.KeyDown && (current.keyCode == KeyCode.Return || current.keyCode == KeyCode.Escape);
			GUI.SetNextControlName("PopupInput");
			if (_focusInput && current.type == EventType.Repaint)
			{
				GUI.FocusControl("PopupInput");
				TextEditor textEditor = (TextEditor)GUIUtility.GetStateObject(typeof(TextEditor), GUIUtility.keyboardControl);
				if (textEditor != null)
				{
					textEditor.text = _inputPopupValue;
					textEditor.SelectAll();
				}
				_focusInput = false;
			}
			_inputPopupValue = GUILayout.TextField(_inputPopupValue, _searchFieldStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Space(10f);
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (GUILayout.Button("OK", new GUILayoutOption[]
			{
				GUILayout.Height(40f)
			}) || flag)
			{
				if (!string.IsNullOrEmpty(_inputPopupValue))
				{
                    _onInputPopupConfirm?.Invoke(_inputPopupValue);
                    _showInputPopup = false;
				}
				if (flag)
				{
					current.Use();
				}
			}
			if (GUILayout.Button("Cancel", new GUILayoutOption[]
			{
				GUILayout.Height(40f)
			}))
			{
				_showInputPopup = false;
			}
			GUILayout.EndHorizontal();
		}

		private void ShowInputPopup(string title, string initialValue, Action<string> onConfirm)
		{
			_inputPopupTitle = title;
			_inputPopupValue = initialValue;
			_onInputPopupConfirm = onConfirm;
			_showInputPopup = true;
			_focusInput = true;
			_popupRect.x = _windowRect.x + (_windowRect.width - _popupRect.width) / 2f;
			_popupRect.y = _windowRect.y + (_windowRect.height - _popupRect.height) / 2f;
		}

		// private void ShowFolderSelector(Action<FavoriteFolder> onSelected)
		// {
		// 	_onFolderSelected = onSelected;
		// 	_showFolderSelector = true;
		// 	_folderSelectorRect = new Rect(_windowRect.x + 50f, _windowRect.y + 50f, 400f, 500f);
		// }

		private void DrawFolderSelector(int id)
		{
			GUI.DragWindow(new Rect(0f, 0f, 1000f, 30f));
			GUILayout.Label("Select Destination Folder", _headerStyle, Array.Empty<GUILayoutOption>());
			_folderSelectorScroll = GUILayout.BeginScrollView(_folderSelectorScroll, GUI.skin.box);
			DrawFolderSelectorTree(Core.Favorites.FolderManager.Root, 0);
			GUILayout.EndScrollView();
			if (GUILayout.Button("Cancel", new GUILayoutOption[]
			{
				GUILayout.Height(30f)
			}))
			{
				_showFolderSelector = false;
			}
		}

		private void DrawFolderSelectorTree(FavoriteFolder folder, int indent)
		{
			if (folder == Core.Favorites.FolderManager.Root)
			{
				foreach (FavoriteFolder folder2 in folder.SubFolders)
				{
					DrawFolderSelectorTree(folder2, indent);
				}
				return;
			}
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Space(indent * 15);
			if (GUILayout.Button(folder.Name, _navButtonStyle, new GUILayoutOption[]
			{
				GUILayout.ExpandWidth(true)
			}))
			{
                // _onFolderSelected?.Invoke(folder);
                _showFolderSelector = false;
			}
			GUILayout.EndHorizontal();
			foreach (FavoriteFolder folder3 in folder.SubFolders)
			{
				DrawFolderSelectorTree(folder3, indent + 1);
			}
		}

		private void HandleResize(float scale)
		{
			switch (Event.current.type)
			{
			case EventType.MouseDown:
				if (!_isResizing)
				{
					Vector2 vector = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
					Rect rect = new Rect((_windowRect.max - _resizeHandleSize) * scale, _resizeHandleSize * scale);
					if (!rect.Contains(vector))
					{
						return;
					}
					_resizePos = _windowRect.size - vector;
					_isResizing = true;
					Event.current.Use();
					return;
				}
				break;
			case EventType.MouseUp:
				if (_isResizing)
				{
					_isResizing = false;
					SaveWindowConfig();
					return;
				}
				break;
			case EventType.MouseDrag:
				break;
			case EventType.Repaint:
				if (_isResizing)
				{
					Vector2 vector2 = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
					_windowRect.width = Mathf.Max(800f, _resizePos.x + vector2.x);
					_windowRect.height = Mathf.Max(500f, _resizePos.y + vector2.y);
				}
				break;
			default:
				return;
			}
		}

		private void DrawCaptureOverlay()
		{
			float captureSize = _captureSize;
			float num = captureSize * 0.5625f;
			float num2 = (Screen.width - captureSize) / 2f;
			float num3 = (Screen.height - num) / 2f;
			if (Event.current.type == EventType.ScrollWheel)
			{
				_captureSize = Mathf.Clamp(_captureSize - Event.current.delta.y * 32f, 256f, Screen.width - 100);
				Event.current.Use();
			}
			GUI.color = new Color(0f, 0f, 0f, 0.6f);
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, num3), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(0f, num3 + num, Screen.width, Screen.height - (num3 + num)), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(0f, num3, num2, num), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(num2 + captureSize, num3, Screen.width - (num2 + captureSize), num), Texture2D.whiteTexture);
			GUI.color = Color.green;
			GUI.DrawTexture(new Rect(num2, num3, captureSize, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(num2, num3 + num - 2f, captureSize, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(num2, num3, 2f, num), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(num2 + captureSize - 2f, num3, 2f, num), Texture2D.whiteTexture);
			GUI.color = Color.white;
			float num4 = 120f;
			float num5 = 35f;
			float num6 = num3 + num + 10f;
			if (GUI.Button(new Rect(num2 + captureSize / 2f - num4 - 10f, num6, num4, num5), "Capture", _contextMenuStyle))
			{
				_isCapturing = true;
			}
			if (GUI.Button(new Rect(num2 + captureSize / 2f + 10f, num6, num4, num5), "Cancel", _contextMenuStyle))
			{
				_isCaptureMode = false;
			}
			if (Event.current.type == EventType.KeyDown)
			{
				if (Event.current.keyCode == KeyCode.Return)
				{
					_isCapturing = true;
				}
				if (Event.current.keyCode == KeyCode.Backspace)
				{
					_isCaptureMode = false;
				}
			}
		}

		private IEnumerator CaptureThumbnailRoutine(MapItem item)
		{
			_isCaptureMode = true;
			_isCapturing = false;
			while (_isCaptureMode && !_isCapturing)
			{
				yield return null;
			}
			if (_isCapturing)
			{
				yield return new WaitForEndOfFrame();
				yield return new WaitForEndOfFrame();
				float captureSize = _captureSize;
				float num = captureSize * 0.5625f;
				Texture2D texture2D = ThumbnailGenerator.CaptureFromScreen(new Rect((Screen.width - captureSize) / 2f, (Screen.height - num) / 2f, captureSize, num));
				Texture2D texture2D2 = ThumbnailGenerator.ResizeTexture(texture2D, 320, 180);
				string text = Path.Combine(Paths.GameRootPath, "UserData/AdvancedMapSearch/Thumbnails");
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				File.WriteAllBytes(Path.Combine(text, string.Format("Map_{0}.png", item.CacheID)), ImageConversion.EncodeToPNG(texture2D2));
				ThumbnailLoader.UpdateSprite(item, texture2D2);
                Destroy(texture2D);
			}
			_isCaptureMode = false;
			_isCapturing = false;
			yield break;
		}

		private static Texture2D _expandTexture;

		private static Texture2D _collapseTexture;

		private static Texture2D _resizeTexture;

		private readonly Vector2 _resizeHandleSize = new Vector2(15f, 15f);

		private Rect _windowRect = new Rect(300f, 300f, 1000f, 700f);

		// private const int WindowID = 88890;

		// private const int ContextMenuID = 88891;

		// private const int FolderContextMenuID = 88892;

		// private const int InputPopupID = 88893;

		// private const int FolderSelectorID = 88894;

		private Tab _currentTab;

		private readonly string[] _tabNames = new string[]
		{
			"All Maps",
			"Newest",
			"Favorites",
			"History"
		};

		private List<MapItem> _filteredList = new List<MapItem>();

		private FavoriteFolder _selectedFolder;

		private string _searchText = "";

		private bool _showContextMenu;

		private Rect _contextMenuRect;

		private MapItem _contextMenuTarget;

		private Vector2 _contextMenuScroll;

		private bool _showFolderMenu;

		private FavoriteFolder _folderMenuTarget;

		private Rect _folderMenuRect;

		private bool _showInputPopup;

		private string _inputPopupTitle;

		private string _inputPopupValue;

		private Action<string> _onInputPopupConfirm;

		private Rect _popupRect = new Rect(0f, 0f, 350f, 150f);

		private bool _showFolderSelector;

		private Rect _folderSelectorRect = new Rect(0f, 0f, 400f, 500f);

		// private readonly Action<FavoriteFolder> _onFolderSelected;

		private Vector2 _folderSelectorScroll;

		private Vector2 _scrollPosRight;

		private Vector2 _scrollPosLeft;

		private GUIStyle _headerStyle;

		private GUIStyle _itemButtonStyle;

		private GUIStyle _itemNameStyle;

		private GUIStyle _navButtonStyle;

		private GUIStyle _navSelectedStyle;

		private GUIStyle _navIconButtonStyle;

		private GUIStyle _folderStyle;

		private GUIStyle _searchLabelStyle;

		private GUIStyle _searchFieldStyle;

		private GUIStyle _contextMenuStyle;

		private bool _stylesInited;

		private bool _isResizing;

		private Vector2 _resizePos;

		// private bool _isMouseOverWindow;

		private bool _isCapturing;

		private bool _isCaptureMode;

		private float _captureSize = 512f;

		private Vector2 _lastWindowPos;

		private Vector2 _lastWindowSize;

		private bool _isInitialized;

		// private readonly bool _shouldFocusSearch;

		public Action OnCloseRequest;

		private bool _focusInput;

		private enum Tab
		{
			All,
			Newest,
			Favorites,
			History
		}
	}
}
