using HarmonyLib;
using Il2Cpp;
using Il2CppMaster;
using Il2CppUI.Think;
using MelonLoader;
using System.Linq;

namespace NEOTwewyArchipelagoMod.HarmonyPatches
{
    [HarmonyPatch(typeof(ThinkingBoard3DSelectController))]
    public static class PatchThinkingBoard3DSelectController
    {
        [HarmonyPrefix]
        [HarmonyPatch("CreateDataList")]
        public static void PreCreateDataList(ThinkingBoard3DSelectController __instance)
        {
            var managementArray = MasterDataBase<BoardManagement>.Array;

            managementArray[0].mDay = FieldCommonData.ConvectDayToDayInfo(SaveLoadController.Get<SaveDataField>().m_CurrentPlayDateDay);
        }
    }

    [HarmonyPatch(typeof(ThinkingBoard3DSelectObject))]
    public static class ThinkingBoard3DSelectObjectPatchArchipelagoBoard
    {
        [HarmonyPostfix]
        [HarmonyPatch("SetParam")]
        public static void PostSetParam(ThinkingBoard3DSelectObject __instance)
        {
            if ((AllBoard.ELabel)__instance.mAllBoard.Id == AllBoard.ELabel.Board_w1d0)
            {
                __instance.mText.text = "Archipelago";
            }
        }
    }

    [HarmonyPatch(typeof(ThinkingBoardScrollController))]
    public static class ThinkingBoardScrollControllerPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch("UpdateBoard")]
        public static void PostUpdateBoard(ThinkingBoardScrollController __instance)
        {
            if (__instance.mAllBoardID == AllBoard.ELabel.Board_w1d0)
            {
                __instance.mTextTitle.Text.SetText("Skills/Message Log");
                __instance.mDayText.SetText($"{Core.syncState.ToString()}");
            }
        }
    }


    [HarmonyPatch(typeof(ThinkingBoardValueObject))]
    public static class PatchThinkingBoardValueObject
    {
        public static bool __thinking_initialized = false;
        private static Queue<string> messages = new Queue<string>();

        public static Dictionary<int, string> first_boards = new Dictionary<int, string>
        {
            { 1001010, "skills"},
            { 1002010, "message_log"},

        };

        public static void EnqueueMessage(string msg)
        {
            if(messages.Count > 20)
            {
                messages.Dequeue();
            }
            messages.Enqueue(msg);
        }

        [HarmonyPostfix]
        [HarmonyPatch("UpdateBoard")]
        public static void UpdateBoard(ThinkingBoardValueObject __instance)
        {
            if (!__thinking_initialized)
            {
                var thinkArray = MasterDataBase<BoardData>.Array;
                foreach (BoardData boardData in thinkArray)
                {
                    if (first_boards.TryGetValue((int)boardData.Id, out string __))
                    {
                        //MelonLogger.Msg("Day 0 start board flag change");
                        boardData.mOpenScenarioFlag[0] = Scenario.EName.System_EnableMenu_Badge;
                        boardData.mCheckScenarioFlag[0] = Scenario.EName.System_EnableMenu_Badge;
                        //boardData.mGrayoutScenarioFlag[0] = Scenario.EName.System_EnableMenu_Badge;
                    }
                }
                __thinking_initialized = true;
            }
            

            //MelonLogger.Msg($"Thinking board updated: {__instance.mBoardData.Id} - {__instance.mText.text}");
            if (first_boards.TryGetValue((int)__instance.mBoardData.Id, out string messageType))
            {
                //string finalString = "Unchecked locations: \n";
                //List<ArchipelagoItem> missingLocations = Core.save.GetMissingLocations();
                //foreach (ArchipelagoItem item in missingLocations)
                //{
                //    finalString += $"- {item.locationName} \n";
                //}

                //__instance.mText.text = finalString;
                if(messageType == "skills")
                {
                    string finalString = "Obtained Skills: \n";
                    foreach (Skill skill in MasterDataBase<Skill>.Array)
                    {
                        SaveDataSkill saveData = SaveLoadController.Get<SaveDataSkill>();
                        if (saveData.GetIsSkill((Skill.ELabel)skill.Id))
                        {
                            if (skill.Name == "Sphere_Reward_Item")
                            {
                                ArchipelagoLocationID locationID = new GameLocationID((long)skill.Id).ToArchipelagoLocation(LocationType.Skill);
                                if (locationID.TryGetItem(out ArchipelagoItem item))
                                {
                                    finalString += $"- {TextManager.GetText(skill.Name)} {item.name} \n";
                                }
                            }
                            else if (skill.Name == "SKL_Name_0033")
                            { //For "Bon Appetit" we should get the shops name
                                foreach (Shop shop in MasterDataBase<Shop>.Array)
                                {
                                    if (shop.Skill == (Skill.ELabel)skill.Id)
                                    {
                                        finalString += $"- {TextManager.GetText(skill.Name)} ({TextManager.GetText(shop.Name)}) \n";
                                        break;
                                    }
                                }

                            }
                            else
                            {
                                finalString += $"- {TextManager.GetText(skill.Name)} \n";
                            }

                        }

                    }
                    __instance.mText.text = finalString;
                }
                else if (messageType == "message_log")
                {
                    string finalString = "";
                    foreach(string msg in messages)
                    {
                        finalString += msg + "------------------\n";
                        finalString += msg + "\n"; 
                    }
                    __instance.mText.text = finalString;
                }
            }
        }
    }
}
