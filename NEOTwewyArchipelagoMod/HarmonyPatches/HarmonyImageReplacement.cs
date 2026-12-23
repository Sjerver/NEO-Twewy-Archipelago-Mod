using HarmonyLib;
using Il2Cpp;
using Il2CppHnLib;
using Il2CppInterop.Runtime;
using Il2CppMaster;
using Il2CppUI.MainMenu.Badge;
using Il2CppUI.Panel;
using Il2CppUI.Utility;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;
using static Il2CppUI.Battle.BattleResultBadgeController;
using static MelonLoader.MelonLogger;

namespace NEOTwewyArchipelagoMod.HarmonyPatches
{
    [HarmonyPatch(typeof(UISpriteBank), nameof(UISpriteBank.GetSprite))]
    public static class UISpriteBankPatch
    {
        public static UIImageLoaderPersonal CharacterIconLoader = new UIImageLoaderPersonal();

        public static void Postfix(ref string atlasPath, ref string spriteName, ref Sprite __result)
        {
            if (spriteName == "bad_99_00_00")
            { //Originally "bad_99_00_00" is the 1 Yen Pin
                byte[] archi_data = File.ReadAllBytes("Mods/NeoTwewyArchipelago/Resources/archi_pin.png");

                Texture2D archi_tex = new Texture2D(2, 2);
                ImageConversion.LoadImage(archi_tex, archi_data);

                Sprite archi_sprite = Sprite.Create(
                    archi_tex,
                    new Rect(0, 0, archi_tex.width, archi_tex.height),
                    new Vector2(0.5f, 0.5f)
                );
                __result = archi_sprite;
            }

        }

        public static void ResetLoader()
        {
            CharacterIconLoader = new UIImageLoaderPersonal();
        }
    }

    //----------------------------------------------------------------------------------------------------------------
    // Generic Icon Replacement logic
    //----------------------------------------------------------------------------------------------------------------
    public static class IconReplacement
    {
        private static string BOOK_PATH = "Mods/NeoTwewyArchipelago/Resources/yellow_book.png";

        public static void SetCustomSprite(ArchipelagoItem item, Image image, Action<Image> setImage)
        {
            if (!item.IsItemFromOurSlot() || item.itemType == ItemType.AllItems)
            {

                AllItems itemObject = MasterDataBase<AllItems>.Get((int)item.id);

                string atlasPath = UIUtility.GetItemAtlasPath(itemObject);
                string spriteName = UIUtility.GetItemImageName(itemObject);

                //MelonLogger.Msg($"{atlasPath} atlas -> spriteName {spriteName}");
                image.sprite = UISpriteBank.Instance.GetSprite(atlasPath, spriteName);
                setImage(image);
            }
            else if (item.itemType == ItemType.SocialNode)
            {
                string iconTexture = "Graphic_resource/UI/MainMenu/Sphere/icon/" + FieldCommonData.m_FieldSkillTreeData.GetIconTexture((SkillTree.ELabel)item.id);
                if (UISpriteBankPatch.CharacterIconLoader.mDataList.ContainsKey("SphereChara" + item.id))
                {
                    Sprite sprite = UISpriteBankPatch.CharacterIconLoader.GetSprite("SphereChara" + item.id, Vector2.zero);

                    image.sprite = sprite;
                    setImage(image);
                }
                else
                {
                    UISpriteBankPatch.CharacterIconLoader.AddLoader("SphereChara" + item.id, iconTexture);
                    UISpriteBankPatch.CharacterIconLoader.Run(
                        DelegateSupport.ConvertDelegate<Il2CppSystem.Action>(() =>
                        {
                            Sprite sprite = UISpriteBankPatch.CharacterIconLoader.GetSprite("SphereChara" + item.id, Vector2.zero);
                            image.sprite = sprite;
                            setImage(image);
                        })
                    );
                }
            }
            else if (item.itemType == ItemType.VIP)
            {
                string brandAtlasPath = BadgeEquipUI.BrandAtlasPath;
                //string brandSpriteName =  UIUtility.GetSpriteAtlasFileName((Brand.ELabel)item.id);
                string brandString = item.id.ToString("D2");
                string brandSpriteName = $"brand_{brandString}";
                Sprite sprite = UISpriteBank.Instance.GetSprite(brandAtlasPath, brandSpriteName);
                image.sprite = sprite;
                setImage(image);
            }
            else if (item.itemType == ItemType.Skill)
            {
                if (!File.Exists(BOOK_PATH))
                {
                    ExtractSprites();
                }

                //Yellow -> Purple
                image.sprite = getColoredSprite(BOOK_PATH, -130f);
                setImage(image);
            }
            else if (item.itemType == ItemType.Keyword)
            {
                if (!File.Exists(BOOK_PATH))
                {
                    ExtractSprites();
                }

                //Yellow -> Light Green
                image.sprite = getColoredSprite(BOOK_PATH, 30f);
                setImage(image);
            }
            else if (item.itemType == ItemType.PlayerCharacter)
            {

                string atlasPath = UIConstValues.GetAtlasPath("Chara/BadgeEquip");
                UISpriteBank.Instance.LoadSpriteAtlas(atlasPath, true, DelegateSupport.ConvertDelegate<Il2CppSystem.Action>(() =>
                {
                    string spriteName = $"UI_menu_01_chara_0{item.id}_sel"; 
                    //MelonLogger.Msg($"{atlasPath} atlas -> spriteName {spriteName}");
                    image.sprite = UISpriteBank.Instance.GetSprite(atlasPath, spriteName);
                    setImage(image);
                }));


            }
        }

        private static void LogAtlasSpriteNames(string atlasPath)
        {
            UISpriteBank.Instance.LoadSpriteAtlas(atlasPath, true, DelegateSupport.ConvertDelegate<Il2CppSystem.Action>(() =>
            {
                MelonLogger.Msg($"Test");

                if (UISpriteBank.Instance.mAtlasCache.TryGetValue(atlasPath, out UISpriteBank.AtlasInfo info))
                {
                    var atlas = info.Atlas;
                    MelonLogger.Msg("Atlas");

                    int count = atlas.spriteCount;
                    MelonLogger.Msg($"Count");

                    var sprites = new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<UnityEngine.Sprite>(count);
                    MelonLogger.Msg($"Fake Sprites");
                    int retrieved = atlas.GetSprites(sprites);
                    MelonLogger.Msg($"Retrieved sprites");

                    MelonLogger.Msg($"Atlas sprite count: {count}");
                    MelonLogger.Msg($"Retrieved sprite count: {retrieved}");

                    for (int i = 0; i < retrieved; i++)
                    {
                        if (sprites[i] == null)
                        {
                            MelonLogger.Warning($"Sprite at index {i} is null");
                            continue;
                        }

                        MelonLogger.Msg($"Sprite: {sprites[i].name}");
                    }
                }
                else
                {
                    MelonLogger.Msg($"Could not get {atlasPath}");
                }

                //MelonLogger.Msg($"{atlasPath} atlas -> spriteName {spriteName}");
                //image.sprite = UISpriteBank.Instance.GetSprite(atlasPath, spriteName);
                //setImage(image);
            }));
        }

        public static Sprite getColoredSprite(string path, float hueShift)
        {
            byte[] data = File.ReadAllBytes(path);

            Texture2D tex = new Texture2D(2, 2);
            ImageConversion.LoadImage(tex, data);

            Color[] pixels = tex.GetPixels();
            for (int i = 0; i < pixels.Length; i++)
            {
                Color pixel = pixels[i];

                Color.RGBToHSV(pixel, out float h, out float s, out float v);
                h = (h + hueShift / 360f + 1f) % 1f;
                Color shifted = Color.HSVToRGB(h, s, v);

                pixels[i] = new Color(shifted.r, shifted.g,shifted.b,pixel.a);
            }

            tex.SetPixels(pixels);
            tex.Apply();

            Sprite newSprite = Sprite.Create(tex,new Rect(0, 0, tex.width, tex.height),new Vector2(0.5f, 0.5f));
            return newSprite;
        }

        public static Texture2D ExtractSpriteTexture(Sprite sprite)
        {
            Texture2D source = sprite.texture;
            Rect rect = sprite.textureRect;

            //MelonLogger.Msg($"Rect: {sprite.rect}");
            //MelonLogger.Msg($"TextureRect: {sprite.textureRect}");
            //MelonLogger.Msg($"TextureRectOffset: {sprite.textureRectOffset}");
            //MelonLogger.Msg($"Texture: {sprite.texture.width}x{sprite.texture.height}");

            RenderTexture renderTexture = RenderTexture.GetTemporary(source.width,source.height,0,RenderTextureFormat.ARGB32);

            Graphics.Blit(source, renderTexture);

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = renderTexture;

            Texture2D readableTexture = new Texture2D((int)rect.width,(int)rect.height,TextureFormat.RGBA32,false);
            rect.y = source.height -(rect.height + rect.y);
            readableTexture.ReadPixels(rect,0,0);

            readableTexture.Apply();

            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(renderTexture);

            return readableTexture;
        }

        public static void ExtractSprites()
        {
            if (!File.Exists(BOOK_PATH))
            {
                AllItems itemObject = MasterDataBase<AllItems>.Get(31125); //Yellow Book

                string atlasPath = UIUtility.GetItemAtlasPath(itemObject);
                string spriteName = UIUtility.GetItemImageName(itemObject);

                Sprite sprite = UISpriteBank.Instance.GetSprite(atlasPath, spriteName);
                Texture2D readableTexture = ExtractSpriteTexture(sprite);

                byte[] png = ImageConversion.EncodeToPNG(readableTexture);
                File.WriteAllBytes(BOOK_PATH, png);
            }
        }

        public static void RemoveSprites()
        {
            File.Delete(BOOK_PATH);
        }
    }

}
