using HutongGames.PlayMaker;
using MSCLoader;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Web;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

namespace MorePoster
{
    public class MorePoster : Mod
    {
        public override string ID => "MorePoster"; // Your (unique) mod ID 
        public override string Name => "More Poster"; // Your mod name
        public override string Author => "VRW"; // Name of the Author (your name)
        public override string Version => "0.1"; // Version
        public override string Description => "A Mod To Add More Poster Anywhere You Want"; // Short description of your mod 
        public override Game SupportedGames => Game.MyWinterCar;

        private List<Texture2D> posTex = new List<Texture2D>();
        private Canvas canvas;
        private GameObject panel, posterPrefab;
        private Text texSelectorUi;
        private SettingsCheckBox debuging;
        private int currentPosterIndex = 0, texIndex = 0;
        private bool selectMode = false, isTexScan;
        private SettingsKeybind addposterkey, delposterkey, selectModeKey;

        private List<GameObject> posters = new List<GameObject>();

        public override void ModSetup()
        {
            SetupFunction(Setup.OnLoad, Mod_OnLoad);
            SetupFunction(Setup.OnSave, Mod_OnSave);
            SetupFunction(Setup.Update, Mod_Update);
            SetupFunction(Setup.ModSettings, Mod_Settings);
        }

        private void Mod_Settings()
        {
            Settings.AddHeader("Poster Setting");
            SettingsButton addPoster = Settings.AddButton(
                "Add Poster", addNewPoster);

            addposterkey = Keybind.Add("addP", "Add Poster Keybind", KeyCode.Semicolon, KeyCode.LeftShift);

            delposterkey = Keybind.Add("delP", "Del Poster Keybind", KeyCode.Delete);

            selectModeKey = Keybind.Add("selM", "Select Mode Keybind", KeyCode.Backslash, KeyCode.LeftShift);

            Settings.AddHeader("Debug");
            debuging = Settings.AddCheckBox(
                "debuging",
                "Debug",
                false
                );
        }

        private void Mod_OnLoad()
        {
            GameObject canvasGO = new GameObject("VrwPackCanvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();

            UnityEngine.Object.DontDestroyOnLoad(canvasGO);

            panel = CreatePanel(
                new Vector2(0, 0),
                new Vector2(0, 0),
                new Vector2(0, 0)
            );
            panel.GetComponent<RectTransform>().anchoredPosition = new Vector2(20, 20);
            texSelectorUi = CreateText(panel, "Cordinate", new Vector2(200, 2));

            if (GameObject.FindObjectOfType<EventSystem>() == null)
            {
                new GameObject("EventSystem",
                    typeof(EventSystem),
                    typeof(StandaloneInputModule));
            }

        }
        private void Mod_OnSave()
        {
            // Called once, when save and quit
            // Serialize your save file here.
        }
        private void Mod_Update()
        {
            if (addposterkey.GetKeybindDown())
                addNewPoster();

            if (delposterkey.GetKeybindDown())
                delposter();

            if (selectModeKey.GetKeybindDown())
                selectMode = !selectMode;

            selectTexture();
        }

        private GameObject CreatePanel(Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot)
        {
            GameObject panelGO = new GameObject("panel");
            panelGO.transform.SetParent(canvas.transform, false);

            Image img = panelGO.AddComponent<Image>();
            img.color = new Color(0, 0, 0, 0);

            RectTransform rt = panelGO.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.sizeDelta = new Vector2(220, 90);
            rt.anchoredPosition = Vector2.zero;

            return panelGO;
        }

        Text CreateText(GameObject parent, string txt, Vector2 pos)
        {
            GameObject go = new GameObject("Times");
            go.transform.SetParent(parent.transform, false);

            Text t = go.AddComponent<Text>();
            t.text = txt;
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = 20;
            t.color = Color.white;

            RectTransform rt = t.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(200, 30);
            rt.anchoredPosition = pos;

            return t;
        }

        private GameObject createPosterObj()
        {
            Vector3 plpos = GameObject.Find("PLAYER").transform.position;
            GameObject poster = GameObject.CreatePrimitive(PrimitiveType.Quad);

            poster.name = $"Poster {currentPosterIndex}";
            currentPosterIndex += 1;

            poster.transform.position = plpos;
            return poster;
        }

        private Texture2D CreatePinkTexture()
        {
            Texture2D tex = new Texture2D(2, 2);

            Color pink = new Color(1f, 0f, 1f);

            tex.SetPixel(0, 0, pink);
            tex.SetPixel(0, 1, pink);
            tex.SetPixel(1, 0, pink);
            tex.SetPixel(1, 1, pink);

            tex.Apply();

            return tex;
        }

        private void loadTexture(string path)
        {
            if (!File.Exists(path))
            {
                ModConsole.LogError("Texture Not Found");
                posTex.Add(CreatePinkTexture());
                return;
            }
            byte[] texture = System.IO.File.ReadAllBytes(path);
            Texture2D tex = new Texture2D(2, 2);
            tex.LoadImage(texture);

            posTex.Add(tex);
        }

        private void selectTexture()
        {
            string[] texName = Directory.GetFiles("Mods/poster/");
            if (!isTexScan)
            {
                foreach (string file in texName)
                {
                    loadTexture(file);
                    if (debuging.GetValue())
                        ModConsole.Log($"Texture name {file}");
                }

                isTexScan = true;

                if (debuging.GetValue())
                    ModConsole.Log($"Found {posTex.Count} Texture");
            }
            if (selectMode)
            {
                float scroll = Input.GetAxis("Mouse ScrollWheel");
                try
                {
                    if (scroll < 0f && texIndex > 0)
                        texIndex -= 1;
                    if (scroll > 0f && texIndex < (posTex.Count-1))
                        texIndex += 1;

                    string fileName = texName[texIndex].Replace("Mods/poster/", string.Empty);

                    texSelectorUi.text = $"{texIndex} {fileName}";
                }
                catch(Exception e)
                {
                    ModConsole.LogError($"{e.Message} | {texIndex}");
                }
            }else
                texSelectorUi.text = "";
        }

        private void addNewPoster()
        {
            Camera cam = Camera.main;
            RaycastHit hit;
            if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 5f))
            {
                posterPrefab = createPosterObj();
                posterPrefab.transform.position = hit.point + (hit.normal * 0.01f);
                posterPrefab.transform.rotation = Quaternion.LookRotation(-hit.normal);

                Renderer rend = posterPrefab.GetComponent<Renderer>();
                Texture2D tex = posTex[texIndex];
                rend.material.mainTexture = tex;

                float aspect = (float)tex.width / tex.height;
                float height = 1f;
                float width = height * aspect;
                posterPrefab.transform.localScale = new Vector3(width, height, 1f);

                posterPrefab.AddComponent<MeshCollider>();
                if(debuging.GetValue())
                    ModConsole.Log($"Created Poster");
                posters.Add(posterPrefab);
            }
        }

        private void delposter()
        {
            RaycastHit hit;
            Camera cam = Camera.main;
            if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 5f))
            {
                GameObject hitobj = hit.transform.gameObject;
                if(hitobj.name.ToLower().Contains("poster"))
                {
                    int indx = posters.IndexOf(hitobj);
                    GameObject.Destroy(hitobj);
                    posters.RemoveAt(indx);
                    if (debuging.GetValue())
                        ModConsole.Log("Remove poster " + indx);
                }
                if (debuging.GetValue())
                    ModConsole.Log(hitobj.name + " | " + hitobj.tag);
            }
        }
    }
}
