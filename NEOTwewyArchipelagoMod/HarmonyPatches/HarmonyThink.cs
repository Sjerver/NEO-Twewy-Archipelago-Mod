using HarmonyLib;
using Il2Cpp;
using Il2CppMaster;
using Il2CppSystem;
using Il2CppUI.Think;
using MelonLoader;
using MelonLoader.TinyJSON;
using System.Linq;
using UnityEngine;
using static Il2Cpp.TextConstants;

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

        public static Dictionary<int, string> day0_boards = new Dictionary<int, string>
        {
            { 1001010, "skills"},
            { 1002010, "message_log"},
            { 1003010, "flags"},

        };

        public static Dictionary<string, EntranceHelpText> progression_help_addons = new Dictionary<string, EntranceHelpText>
        {
            //Ryoji Good Imprint
            { "board_w1d5_T4_m2", new EntranceHelpText(HelpType.Entrance, "W1D5-Center I to W1D5-Spain I", "A combination of these [Keywords] should do the trick:")},
            //Internet Buy Imprint
            { "board_w1d5_T8_m1", new EntranceHelpText(HelpType.Entrance, "W1D5-TOWER to W1D5-Scramble", "A combination of these [Keywords] should do the trick:")},
            //Ryoji Bad Imprint
            { "board_w1d5_T17_m1", new EntranceHelpText(HelpType.Entrance, "W1D5-Replay to W1D5-Boss", "A combination of these [Keywords] should do the trick:")},
            //Peroxidoll Staff Imprint
            { "board_w1d5_T25_m1", new EntranceHelpText(HelpType.Imprint, "13:00 Staff", "A combination of these [Keywords] should do the trick:")},
            //Buddy Rapids Imprint
            { "board_w1d5_T29", new EntranceHelpText(HelpType.Imprint, "Imprint Buddy Rapids", "A combination of these [Keywords] should do the trick:")},
            //Yuika Kaga Imprint
            { "board_sub17_T30_m1", new EntranceHelpText(HelpType.Entrance, "W1D5-Scramble to W1D5-Fangirl", "A combination of these [Keywords] should do the trick:")},

            //Midaregami
            { "board_w1d2_T3_m1", new EntranceHelpText(HelpType.Entrance, "W1D2-104 to W1D2-Dogenzaka", "One of these items should help us progress:")},
            //Joli becot thread
            { "board_w1d3_T3", new EntranceHelpText(HelpType.Entrance, "W1D3-Scramble II to W1D3-Center", "It seems like you can hint for 'Joli Becot Thread' to figure out how to get them...")},

            //Day 7 Tower -> Spain All garagara Threads
            { "board_w1d7_T3_m2", new EntranceHelpText(HelpType.Entrance, "W1D7-TOWER to W1D7-Spain", "") },
            //Day 7 O-EAST -> 104 Top o Topo Thread 
            { "board_w1d7_T9_m1", new EntranceHelpText(HelpType.Entrance, "W1D7-O-EAST to W1D7-104", "") },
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
                    if (day0_boards.TryGetValue((int)boardData.Id, out string __))
                    {
                        //MelonLogger.Msg("Day 0 start board flag change");
                        boardData.mOpenScenarioFlag[0] = Scenario.EName.System_EnableMenu_Badge;
                        if(boardData.mCheckScenarioFlag.Count > 0)
                        {
                            boardData.mCheckScenarioFlag[0] = Scenario.EName.System_EnableMenu_Badge;
                        }
                        //boardData.mGrayoutScenarioFlag[0] = Scenario.EName.System_EnableMenu_Badge;
                    }
                }
                __thinking_initialized = true;
            }
            
            if(progression_help_addons.TryGetValue(__instance.mBoardData.mBoardtext, out EntranceHelpText progression))
            {
                __instance.mText.text += progression.GetMessage();
            }

            //MelonLogger.Msg($"Thinking board updated: {__instance.mBoardData.Id} - {__instance.mText.text}");
            if (day0_boards.TryGetValue((int)__instance.mBoardData.Id, out string messageType))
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
                    SaveDataSkill saveData = SaveLoadController.Get<SaveDataSkill>();
                    foreach (Skill skill in MasterDataBase<Skill>.Array)
                    {
                        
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

                    finalString += "------------------\n";
                    finalString += "Obtained Keywords: \n";
                    SaveDataSns saveDataSns = SaveLoadController.Get<SaveDataSns>();
                    foreach (Il2CppMaster.ImprintKeyword keyword in MasterDataBase<Il2CppMaster.ImprintKeyword>.Array)
                    {
                        if (saveDataSns.GetIsImprintKeyword((Il2CppMaster.ImprintKeyword.ELabel)keyword.Id))
                        {
                            finalString += $"- {TextManager.GetText(keyword.Keyword)} \n";
                        }
                    }
                    __instance.mText.text = finalString;
                }
                else if (messageType == "message_log")
                {
                    string finalString = "";
                    foreach(string msg in messages)
                    {
                        finalString += "------------------\n";
                        finalString += msg + "\n"; 
                    }
                    __instance.mText.text = finalString;
                }
                else if(messageType == "flags" && Core.FLAG_VIEW)
                {
                    __instance.mText.text = "";
                    //foreach (Scenario.EName flag in Core.questReadyFlags.Values)
                    //{
                    //    bool currentValue = SaveLoadController.Get<SaveDataField>().GetScenarioFlag(flag);
                    //    __instance.mText.text += $"{flag} = {currentValue}" + "\n";
                    //}

                    //int memberCount = SaveLoadController.Get<SaveDataPlayerTeam>().GetMemberCount();
                    //__instance.mText.text += $"{memberCount}";
                    //int iVar14 = 0;
                    //do
                    //{
                    //    SaveDataPlayerTeam.IPlayerData playerData = SaveLoadController.Get<SaveDataPlayerTeam>().GetTeamMenuPlayer(iVar14);
                    //    MelonLogger.Msg(playerData.PlayerId);
                    //    iVar14 = iVar14 + 1;
                    //} while (iVar14 < memberCount);

                    //SaveDataEquip saveDataEquip = SaveLoadController.Get<SaveDataEquip>();
                    //for (int deck = 0; deck < 3; deck++)
                    //{
                    //    for (int slot = 0; slot < 6; slot++)
                    //    {
                    //        var badge = saveDataEquip.GetEquipBadge(slot, deck);

                    //        __instance.mText.text += $"Deck {deck}, Slot {slot}: ";

                    //        if (badge == null)
                    //        {
                    //            __instance.mText.text += "NULL\n";
                    //            continue;
                    //        }

                    //        __instance.mText.text += $"Badge ID {badge.Id}";

                    //        if (badge.Id != Badge.ELabel.Invalid)
                    //        {
                    //            Badge realBadge = MasterDataBase<Badge>.Get((int)badge.Id);

                    //            if (realBadge != null)
                    //            {
                    //                string name = TextManager.GetText(realBadge.ItemName);
                    //                __instance.mText.text += $" - Badge: {name}";
                    //            }
                    //            else
                    //            {
                    //                __instance.mText.text += " - Master Badge not found";
                    //            }
                    //        }

                    //        __instance.mText.text += "\n";
                    //    }
                    //}
                }
            }
        }
    }

    public class EntranceHelpText
    {
        private string preamble;
        private string name;
        public HelpType help_type;

        public EntranceHelpText(HelpType help_type, string entrance_name, string preamble)
        {
            this.name = entrance_name;
            this.preamble = preamble;
            this.help_type = help_type;
        }

        public string GetMessage()
        {
            string currentMessage = "\n" + name + "\n";

            switch (help_type)
            {
                case HelpType.Entrance:
                    if (!NEOTwewyDataManager.ENTRANCES.ContainsKey(name))
                    {
                        return currentMessage;
                    }
                    //Check Entrance condition

                    Entrance entrance = NEOTwewyDataManager.ENTRANCES[name];

                    if (!entrance.Resolve())
                    {
                        return currentMessage;
                    }

                    Rule rule = entrance.rule;

                    currentMessage += rule.GetResolutionString() + "\n";
                    return currentMessage;
                case HelpType.Imprint:
                    if (!NEOTwewyDataManager.IMPRINT_RULES.ContainsKey(name))
                    {
                        return currentMessage;
                    }
                    rule = NEOTwewyDataManager.IMPRINT_RULES[name];

                    currentMessage += rule.GetResolutionString() + "\n";
                    return currentMessage;
                default:
                    MelonLogger.Error($"HelpType {help_type} currently not implemented ");
                    break;

            }
            return currentMessage;
        }
    }

    public enum HelpType
    {
        Entrance,
        Location,
        Imprint
    }
}
