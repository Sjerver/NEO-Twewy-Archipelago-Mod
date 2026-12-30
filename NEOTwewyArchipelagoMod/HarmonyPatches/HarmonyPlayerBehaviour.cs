using HarmonyLib;
using Il2Cpp;
using Il2CppCriMana;
using Il2CppCustomAssets;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppMaster;
using Il2CppScenario;
using Il2CppSystem.Linq;
using Il2CppUI.Utility;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using static Il2Cpp.TextConstants;
using static Il2CppCustomComponents.FixedSpriteParameterTable;
using static Il2CppCustomComponents.LinedRectGraphic.LinedRect;
using static MelonLoader.MelonLogger;

namespace NEOTwewyArchipelagoMod.HarmonyPatches
{
    [HarmonyPatch(typeof(SaveDataPlayerTeam))]
    public static class PatchJoinMember
    {
        [HarmonyPatch("JoinPlayerMember")]
        [HarmonyPostfix]
        public static void PostJoinPlayerMember(BattlePlayer.ELabel playerID, bool __result)
        {
            //MelonLogger.Msg($"JoinPlayerMember {__result}");
        }
    }

    [HarmonyPatch(typeof(AddCharacterExtension))]
    class PatchScenarioJoinCharacter
    {
        
        public static void TriggerCustomJoin(ArchipelagoItem item)
        {
            BattlePlayer.ELabel character = (BattlePlayer.ELabel)item.id;
            bool alreadyJoined = SaveLoadController.Get<SaveDataPlayerTeam>().IsJoinedPlayerMember(character, false);
            //MelonLogger.Msg($"{character} has already joined ? {alreadyJoined}");
            AddCharacterExtension.ScenarioJoinCharacter(character, false, false);
        }
        
        [HarmonyPatch("Accept")]
        [HarmonyPrefix]
        public static bool PreAccept(AddCharacterExtension __instance, int index, bool evaluation)
        {
            
            //Stop conditions
            if (!evaluation) { return false; } //Otherwise they can trigger early
            if(!ModOptions.player_characters && __instance.CalcOperator == AddCharacterExtension.ECharacterOperator.Join)
            { //If not randomized do normal character joins!
                return true;
            }

            GameLocationID gameId = new GameLocationID(index);
            if (__instance.CalcOperator == AddCharacterExtension.ECharacterOperator.Leave)
            {
                gameId = new GameLocationID(index + 10);
            }
            ArchipelagoLocationID archipelagoLocationID = gameId.ToArchipelagoLocation(LocationType.PlayerCharacter);
            Core.save.enqueueLocation(archipelagoLocationID);

            //Can not return true since otherwise it checks for current day
            return false;
        }

        [HarmonyPatch("ScenarioJoinCharacter")]
        [HarmonyPostfix]
        public static void PostfixScenarioJoinCharacter(BattlePlayer.ELabel inPlayerID, bool inIsCheckSystem, ref bool inIsNewestDateDay, bool __result)
        {
            //MelonLogger.Msg($"Post ScenarioJoinCharacter {inPlayerID} => {__result}");
            if (inPlayerID == BattlePlayer.ELabel.Rindou || inPlayerID == BattlePlayer.ELabel.Fret || inPlayerID == BattlePlayer.ELabel.Minamimoto)
            {
                //Replicated equip logic from ScenarioJoinCharacter that does not occur for Rindo, Fret, Minamimoto
                SaveDataEquip saveDataEquip = SaveLoadController.Get<SaveDataEquip>();
                SaveDataBadge saveDataBadges = SaveLoadController.Get<SaveDataBadge>();

                int equipIndex = SaveLoadController.Get<SaveDataEquip>().GetEquipIndex(inPlayerID);

                Il2CppSystem.Collections.Generic.List<SaveDataBadge.IMyBadge> allBadges = saveDataBadges.GetMyBadgeList().ToList();

                //we need to assign a valid badge for each deck
                for (int deckNumber = 0; deckNumber < 3; deckNumber++)
                {

                    Il2CppSystem.Collections.Generic.HashSet<PsychicKeys.EName> emptyKeys = new();
                    Il2CppSystem.Collections.Generic.HashSet<PsychicKeys.EName> godKeys = new();

                    AddCharacterExtension.CreateEmptyKeyAsainnHash(deckNumber, ref emptyKeys, ref godKeys);

                    SaveDataBadge.IMyBadge selectedBadge = AddCharacterExtension.FindEquipBadge(allBadges, emptyKeys, godKeys);

                    if (selectedBadge == null)
                    {
                        //MelonLogger.Msg("AddEquipBadge");
                        selectedBadge = AddCharacterExtension.AddEquipBadge(emptyKeys);
                    }
                    if(selectedBadge.GetMaster().PsychicKey == PsychicKeys.EName.Invalid)
                    {
                        MelonLogger.Error($"Selected Badge {TextManager.GetText(selectedBadge.GetMaster().ItemName)}");
                        return;
                    }
                    bool badgeGotEquipped = saveDataEquip.EquipBadge(equipIndex, selectedBadge, deckNumber);
                    string badgeName = TextManager.GetText(selectedBadge.GetMaster().ItemName);
                    //MelonLogger.Msg($"EquipBadge({equipIndex}, {selectedBadge.Id} {deckNumber}) => {badgeGotEquipped}");
                }
            } 
        }
    }



    //----------------------------------------------------Battle CutIn
    [HarmonyPatch(typeof(BattleStartCutinUI))]
    public static class PatchBattleStartCutinUI
    {
        [HarmonyPatch("Initialize")]
        [HarmonyPrefix]
        public static void PreInitialize(BattleStartCutinUI __instance, Sprite inNoizeSprite, ref Il2CppReferenceArray<Sprite> inCharaSpriteList, ref Il2CppReferenceArray<Sprite> inCharaShadowSpriteList, BattleSharedParam shareParam)
        {
            if (inCharaSpriteList.Length != 1) { return; }

            var regular = inCharaSpriteList[0];
            var shadow = inCharaShadowSpriteList[0];

            inCharaSpriteList = new Il2CppReferenceArray<Sprite>(2);
            inCharaShadowSpriteList = new Il2CppReferenceArray<Sprite>(2);

            inCharaSpriteList[0] = regular;
            inCharaSpriteList[1] = regular;

            inCharaShadowSpriteList[0] = shadow;
            inCharaShadowSpriteList[1] = shadow;
        }
    }
}
