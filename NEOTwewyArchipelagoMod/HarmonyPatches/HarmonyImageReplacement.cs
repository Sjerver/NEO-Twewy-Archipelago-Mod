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
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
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
        public static void SetCustomSprite(ArchipelagoItem item, Image image, Action<Image> setImage)
        {
            image.canvasRenderer.SetColor(Color.white);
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
                        DelegateSupport.ConvertDelegate<Il2CppSystem.Action>(() => {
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
            //else if (item.itemType == ItemType.Skill)
            //{
            //    AllItems itemObject = MasterDataBase<AllItems>.Get(31125); //Yellow Book

            //    string atlasPath = UIUtility.GetItemAtlasPath(itemObject);
            //    string spriteName = UIUtility.GetItemImageName(itemObject);

            //    Sprite sprite = UISpriteBank.Instance.GetSprite(atlasPath, spriteName);

            //    image.sprite = sprite;
            //    image.canvasRenderer.SetColor(new Color(0.545f, 0.31f, 0.612f));
            //    setImage(image);
            //}
            //else if (item.itemType == ItemType.Keyword)
            //{
            //    AllItems itemObject = MasterDataBase<AllItems>.Get(31125); //Yellow Book

            //    string atlasPath = UIUtility.GetItemAtlasPath(itemObject);
            //    string spriteName = UIUtility.GetItemImageName(itemObject);

            //    Sprite sprite = UISpriteBank.Instance.GetSprite(atlasPath, spriteName);

            //    image.sprite = sprite;
            //    image.canvasRenderer.SetColor(new Color(0.949f, 0.612f, 0f));
            //    setImage(image);
            //}
        }
    }

}
