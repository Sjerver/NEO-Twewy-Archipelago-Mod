using HarmonyLib;
using Il2Cpp;
using Il2CppHnLib;
using Il2CppMaster;
using Il2CppScenario;
using Il2CppUI;
using Il2CppUI.Field;
using Il2CppUI.Shop;
using Il2CppUI.Think;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using static Il2CppCustomComponents.LinedRectGraphic.LinedRect;
using static Il2CppUI.Report.UINoiseReport;

namespace NEOTwewyArchipelagoMod.HarmonyPatches
{
    [HarmonyPatch(typeof(UIStruggle))]
    public static class UIStrugglePatch
    {
        [HarmonyPatch("State_Result_GetItemIn")]
        [HarmonyPrefix]
        public static void PreState_Result_GetItemIn(UIStruggle __instance)
        {
            GameLocationID gameLocationID = new GameLocationID(__instance.mStruggleRewards.mId * 10 + __instance.mCheckRewardCount);
            ArchipelagoLocationID archipelagoLocationID = gameLocationID.ToArchipelagoLocation(LocationType.Struggle);

            if (Core.save.TryGetArchipelagoItem(archipelagoLocationID, out ArchipelagoItem item))
            {
                if ((long)__instance.mStruggleRewards.Reward1st[__instance.mCheckRewardCount] == Core.ARCHIPELAGO_ITEM_ID)
                {
                    PatchDialogGetUI.currentItem = item;
                } else
                {
                    PatchDialogGetUI.currentItem = null;
                }
                Core.save.enqueueLocation(archipelagoLocationID);
            }
        }

        [HarmonyPatch("OnControllerSceneCreateEnd")]
        [HarmonyPostfix]
        public static void PostOnControllerSceneCreateEnd(UIStruggle __instance)
        {
            Struggle struggle = __instance.mStruggleParam;
            StruggleRewards struggleRewards = MasterDataBase<StruggleRewards>.Get((int)struggle.mRewards);
            if (__instance.mRewardItemImageArray == null)
            {
                MelonLogger.Msg($"mRewardItemImageArray is null");
                return;
            }
            for (int i = 0; i< struggleRewards.Reward1st.Length; i++)
            {
                GameLocationID gameLocationID = new GameLocationID(struggleRewards.mId * 10 + i);
                ArchipelagoLocationID archipelagoLocationID = gameLocationID.ToArchipelagoLocation(LocationType.Struggle);
                if (Core.save.TryGetArchipelagoItem(archipelagoLocationID, out ArchipelagoItem item))
                {
                    int index = i;
                    IconReplacement.SetCustomSprite(item, __instance.mRewardItemImageArray[i], image => SetImage(__instance,image, index));

                    string textkey = $"Reward{i}";
                    __instance.SetText(textkey, item.name);
                }
            }
        }

        public static void SetImage(UIStruggle __instance, Image image, int index)
        {
            __instance.mRewardItemImageArray[index] = image;
        }
    }

    [HarmonyPatch(typeof(UIMap.StruggleData))]
    public static class UIMapStruggleDataPatch
    {
        [HarmonyPatch("UpdateRewardWindow")]
        [HarmonyPostfix]
        public static void PostUpdateRewardWindow(UIMap.StruggleData __instance)
        {
            Struggle struggle = __instance.mMasterStruggle;
            StruggleRewards struggleRewards = MasterDataBase<StruggleRewards>.Get((int)struggle.mRewards);

            for (int i = 0; i < struggleRewards.Reward1st.Length; i++)
            {
                GameLocationID gameLocationID = new GameLocationID(struggleRewards.mId * 10 + i);
                ArchipelagoLocationID archipelagoLocationID = gameLocationID.ToArchipelagoLocation(LocationType.Struggle);
                if (Core.save.TryGetArchipelagoItem(archipelagoLocationID, out ArchipelagoItem item))
                {
                    int index = i;
                    IconReplacement.SetCustomSprite(item, __instance.mRewardItemImageArray[i], image => SetImage(__instance, image, index));

                    string textkey = $"text_reward_{i}";
                    __instance.mTextAccessor.SetText(textkey, item.name);
                }
            }
        }

        public static void SetImage(UIMap.StruggleData __instance, Image image, int index)
        {
            __instance.mRewardItemImageArray[index] = image;
        }
    }


}
