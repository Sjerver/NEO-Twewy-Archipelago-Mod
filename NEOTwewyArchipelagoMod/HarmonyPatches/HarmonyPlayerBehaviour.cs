using HarmonyLib;
using Il2Cpp;
using Il2CppMaster;
using Il2CppScenario;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEOTwewyArchipelagoMod.HarmonyPatches
{
    [HarmonyPatch(typeof(SaveDataPlayerTeam), "JoinMember")]
    public static class PatchJoinMember
    {
        public static void Prefix(int __0, BattlePlayer.ELabel __1)
        {
            //Triggered for Minamimoto Day 3
            //Did not trigger revisiting w2d7, but did trigger on normal visit

            //MelonLogger.Msg($"Member joined index {__0} and Label {__1}");
            //if (CustomEventData.memberToRewardID.TryGetValue(__1, out GameLocationID rewardID))
            //{
            //    ArchipelagoLocationID location = ArchipelagoData.GetArchipelagoLocation(rewardID, LocationType.ScenarioReward);
            //    //if(Core.save.TryGetArchipelagoItem(location, out ArchipelagoItem item))
            //    //{
            //    //    if (item.id == Core.ARCHIPELAGO_ITEM_ID && !Core.save.IsLocationChecked(location))
            //    //    {
            //    //        Core.archiItemDisplayQueue.Enqueue(item);
            //    //    }
            //    //}
            //    Core.save.enqueueLocation(location);
            //}

        }
    }

    [HarmonyPatch(typeof(AddCharacterExtension))]
    class PatchScenarioJoinCharacter
    {

        [HarmonyPatch("Accept")]
        [HarmonyPrefix]
        public static bool PreAccept(AddCharacterExtension __instance, int index, bool evaluation)
        {
            
            bool executeNormalCode = false;
            //TODO: Add check for option here -> If option not set just return true!
            if (__instance.CalcOperator == AddCharacterExtension.ECharacterOperator.Join)
            {
                //Assign location ID
                //TODO: For now to only prevent "
                executeNormalCode = true;
            }
            else
            {
                //Leave has a different Location ID
            }
            if (!evaluation) { return executeNormalCode; } //Otherwise they can trigger early



            //if (CustomEventData.memberToRewardID.TryGetValue(__1, out GameLocationID rewardID))
            //{
            //    ArchipelagoLocationID location = ArchipelagoData.GetArchipelagoLocation(rewardID, LocationType.ScenarioReward);
            //    //if(Core.save.TryGetArchipelagoItem(location, out ArchipelagoItem item))
            //    //{
            //    //    if (item.id == Core.ARCHIPELAGO_ITEM_ID && !Core.save.IsLocationChecked(location))
            //    //    {
            //    //        Core.archiItemDisplayQueue.Enqueue(item);
            //    //    }
            //    //}
            //    Core.save.enqueueLocation(location);
            //}


        
            //Can not return true since otherwise it checks for current day
            return executeNormalCode;
        }


        //[HarmonyPatch("ScenarioJoinCharacter")]
        //[HarmonyPrefix]
        //public static void PrefixScenarioJoinCharacter(BattlePlayer.ELabel __0, bool __1, ref bool __2)
        //{
        //    //Setting it to false doesn't do anything to minamimoto joining
        //    //This Method does not trigger when replaying w2d7
        //    //if (Core.DEBUG) { MelonLogger.Msg($"Prefix ScenarioJoinCharacter with playerID {__0} checkSystem {__1} and isNewestDateDay {__2}"); }
        //    ;
        //    //__2 = false;
        //}

        //[HarmonyPatch("ScenarioJoinCharacter")]
        //[HarmonyPostfix]
        //public static void PostfixScenarioJoinCharacter(BattlePlayer.ELabel __0, bool __1, ref bool __2)
        //{

        //    //if (Core.DEBUG)
        //    //{
        //    //    MelonLogger.Msg($"Postfix ScenarioJoinCharacter with playerID {__0} checkSystem {__1} and isNewestDateDay {__2}");
        //    //}
        //}
    }
}
