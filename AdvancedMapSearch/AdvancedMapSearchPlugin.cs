using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using AdvancedMapSearch.Core;
using AdvancedMapSearch.Core.Favorites;
using AdvancedMapSearch.Thumbs;
using AdvancedMapSearch.UI;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Studio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AdvancedMapSearch
{
	[BepInPlugin("com.mikke.hs2.advancedmapsearch", "Advanced Map Search", "1.0.1")]
	[BepInProcess("StudioNEOV2")]
	public class AdvancedMapSearchPlugin : BaseUnityPlugin
	{
		internal AdvancedMapSearchUI Interface { get; private set; }

		public static ConfigEntry<KeyboardShortcut> KeyShowUI { get; private set; }

		public static ConfigEntry<float> WindowX { get; private set; }

		public static ConfigEntry<float> WindowY { get; private set; }

		public static ConfigEntry<float> WindowW { get; private set; }

		public static ConfigEntry<float> WindowH { get; private set; }

		public static ConfigEntry<float> InterfaceScale { get; private set; }

		public static ConfigEntry<float> FontSizeScale { get; private set; }

		public static ConfigEntry<int> NewestItemsCount { get; private set; }

		public static ConfigEntry<int> RecentsCount { get; private set; }

		public static ConfigEntry<bool> AllowFullBatchGeneration { get; private set; }

		internal MapFavorites Favorites { get; private set; }

		internal MapRecents Recents { get; private set; }

		public IEnumerable<MapItem> MapList
		{
			get
			{
				return MapItemLoader.MapList;
			}
		}

		private void Awake()
		{
            Logger = base.Logger;
            Instance = this;
            KeyShowUI = Config.Bind("General", "Show Window", new KeyboardShortcut(KeyCode.F10, new KeyCode[]
			{
				KeyCode.LeftAlt
			}), "Toggle the Advanced Map Search window.");
            WindowX = Config.Bind("UI", "Window X", 300f, "Window X position.");
            WindowY = Config.Bind("UI", "Window Y", 300f, "Window Y position.");
            WindowW = Config.Bind("UI", "Window Width", 1000f, "Window width.");
            WindowH = Config.Bind("UI", "Window Height", 700f, "Window height.");
            InterfaceScale = Config.Bind("UI", "Interface Scale", 1f, new ConfigDescription("Scale of the UI", new AcceptableValueRange<float>(0.5f, 3f), Array.Empty<object>()));
            FontSizeScale = Config.Bind("UI", "Font Size Scale", 1.2f, new ConfigDescription("Scale of the text font size", new AcceptableValueRange<float>(0.5f, 3f), Array.Empty<object>()));
            NewestItemsCount = Config.Bind("General", "Newest Items Count", 200, new ConfigDescription("Number of items to show in Newest mode.", new AcceptableValueRange<int>(0, 500), Array.Empty<object>()));
            RecentsCount = Config.Bind("General", "Recents Count", 20, "Number of recent maps to keep.");
            AllowFullBatchGeneration = Config.Bind("Dangerous Tools", "Allow Full Batch Generation", false, "Enable the 'Generate All' button. Use with caution.");
			_harmony = Harmony.CreateAndPatchAll(typeof(AdvancedMapSearchPlugin), null);
            StartCoroutine(InitializeData());
		}

		private IEnumerator InitializeData()
		{
			yield return new WaitUntil(() => Singleton<Studio.Studio>.Instance != null);
			yield return new WaitUntil(() => Singleton<Info>.Instance != null && Singleton<Info>.Instance.dicMapLoadInfo != null);
            Favorites = new MapFavorites(_favesPath, true, delegate()
			{
				AdvancedMapSearchUI @interface = Interface;
				if (@interface == null)
				{
					return;
				}
				@interface.RefreshList();
			});
			Recents = new MapRecents(_recentsPath, RecentsCount.Value);
			ThumbnailLoader.Init();
			MapItemLoader.LoadMaps();
			_uiObject = new GameObject("AdvancedMapSearchUI_Obj");
			_uiObject.transform.SetParent(transform);
			Interface = _uiObject.AddComponent<AdvancedMapSearchUI>();
			Interface.InitWindowRect();
			Interface.OnCloseRequest = delegate()
			{
				if (_uiObject.activeSelf)
				{
					if (_addCtrl != null && _myIndex != -1)
					{
						_addCtrl.OnClick(_myIndex);
					}
					if (_uiObject.activeSelf)
					{
						_uiObject.SetActive(false);
					}
				}
			};
			_uiObject.SetActive(false);
            Logger.LogInfo("AdvancedMapSearch Initialized.");
			yield break;
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(AddButtonCtrl), "Start")]
		public static void OnAddButtonCtrlStart(AddButtonCtrl __instance)
		{
			Instance?.CreateAddMenuButton(__instance);
		}

		private void CreateAddMenuButton(AddButtonCtrl addCtrl)
		{
			try
			{
				_addCtrl = addCtrl;
				Transform transform = null;
				ScrollRect componentInChildren = addCtrl.GetComponentInChildren<ScrollRect>();
				if (componentInChildren)
				{
					transform = componentInChildren.content;
				}
				if (transform == null)
				{
                    Logger.LogError("Could not find Content in AddButtonCtrl.");
				}
				else
				{
					Transform transform2 = transform.Find("Map");
					if (transform2 == null && transform.childCount > 0)
					{
						transform2 = transform.GetChild(0);
					}
					if (transform2 == null)
					{
                        Logger.LogError("No reference button found to clone.");
					}
					else
					{
						GameObject gameObject = Instantiate(transform2.gameObject, transform);
						gameObject.name = "AdvancedMapSearchBtn";
						gameObject.transform.SetAsLastSibling();
						Button component = gameObject.GetComponent<Button>();
						Text componentInChildren2 = gameObject.GetComponentInChildren<Text>();
						if (componentInChildren2)
						{
							componentInChildren2.text = "Adv.Map";
						}
						TMP_Text componentInChildren3 = gameObject.GetComponentInChildren<TMP_Text>();
						if (componentInChildren3)
						{
							componentInChildren3.text = "Adv.Map";
						}
						Type typeFromHandle = typeof(AddButtonCtrl);
						FieldInfo field = typeFromHandle.GetField("commonInfo", BindingFlags.Instance | BindingFlags.NonPublic);
						Type nestedType = typeFromHandle.GetNestedType("CommonInfo", BindingFlags.NonPublic);
						if (field == null || nestedType == null)
						{
                            Logger.LogError("Reflection failed: Could not find commonInfo field or type.");
						}
						else
						{
							object obj = Activator.CreateInstance(nestedType);
							nestedType.GetField("obj").SetValue(obj, _uiObject);
							nestedType.GetField("button").SetValue(obj, component);
							Array array = (Array)field.GetValue(addCtrl);
							int length = array.Length + 1;
							_myIndex = array.Length;
							Array array2 = Array.CreateInstance(nestedType, length);
							Array.Copy(array, array2, array.Length);
							array2.SetValue(obj, _myIndex);
							field.SetValue(addCtrl, array2);
							component.onClick.RemoveAllListeners();
							component.onClick.AddListener(delegate()
							{
								addCtrl.OnClick(_myIndex);
							});
							gameObject.SetActive(true);
                            Logger.LogInfo(string.Format("Advanced Map Search button injected at index {0}.", _myIndex));
						}
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Logger;
				string str = "Failed to inject Add button: ";
				Exception ex2 = ex;
				logger.LogError(str + (ex2?.ToString()));
			}
		}

		private void OnDestroy()
		{
			Harmony harmony = _harmony;
			harmony?.UnpatchSelf();
			ThumbnailLoader.Dispose();
		}

		private void Update()
		{
			if (KeyShowUI.Value.IsDown())
			{
				bool flag = false;
				if (_addCtrl == null)
				{
					_addCtrl = FindObjectOfType<AddButtonCtrl>();
				}
				if (_addCtrl != null && _myIndex != -1 && _uiObject != null)
				{
					bool activeSelf = _uiObject.activeSelf;
					try
					{
						_addCtrl.OnClick(_myIndex);
						if (_uiObject.activeSelf != activeSelf)
						{
							flag = true;
						}
					}
					catch (Exception ex)
					{
						ManualLogSource logger = Logger;
						string str = "AddButtonCtrl.OnClick failed: ";
						Exception ex2 = ex;
						logger.LogWarning(str + (ex2?.ToString()));
					}
				}
				if (!flag && _uiObject != null)
				{
					_uiObject.SetActive(!_uiObject.activeSelf);
				}
			}
			if (Interface != null && Interface.isActiveAndEnabled)
			{
				ThumbnailLoader.OnUpdate();
			}
		}

		public void LoadMap(MapItem info)
		{
			info.Load();
			Recents.Add(info.CacheID);
		}

		public const string GUID = "com.mikke.hs2.advancedmapsearch";

		public const string PluginName = "Advanced Map Search";

		public const string Version = "1.0.0";

		internal static new ManualLogSource Logger;

		internal static AdvancedMapSearchPlugin Instance;

		private GameObject _uiObject;

		private static readonly string _favesPath = Path.Combine(Paths.CachePath, "AdvancedMapSearch_Favorites.txt");

		private static readonly string _recentsPath = Path.Combine(Paths.CachePath, "AdvancedMapSearch_Recents.txt");

		private Harmony _harmony;

		private AddButtonCtrl _addCtrl;

		private int _myIndex = -1;
	}
}
