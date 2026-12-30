using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Exceptions;
using Archipelago.MultiClient.Net.MessageLog.Messages;
using Archipelago.MultiClient.Net.MessageLog.Parts;
using Archipelago.MultiClient.Net.Models;
using Harmony;
using Il2Cpp;
using Il2CppCriMana;
using Il2CppInterop.Runtime;
using Il2CppMaster;
using Il2CppTMPro;
using MelonLoader;
using NEOTwewyArchipelagoMod.HarmonyPatches;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.Data;
using UnityEngine;
using static Il2CppRootMotion.FinalIK.InteractionObject;
using static MelonLoader.MelonLogger;

[assembly: MelonInfo(typeof(NEOTwewyArchipelagoMod.Core), "NEOTwewyArchipelagoMod", "0.1.0", "Sjerver", null)]
[assembly: MelonGame("SQUARE ENIX", "NEO: The World Ends with You")]

namespace NEOTwewyArchipelagoMod
{
    public class Core : MelonMod
    {
        //Essentially static constants
        public static string GAME_NAME = "NEO: The World Ends with You";
        public static long ARCHIPELAGO_ITEM_ID = 5000;

        public static bool DEBUG = false;
        public static bool ENEMY_HP_1 = false;
        public static bool FLAG_VIEW = false;

        public static KeyCode SKIP_DAY_BUTTON = KeyCode.F5;

        //For stuff we call one time once we reach the field scene
        public bool initalized = false;

        //Lists of flags that should always have a certain value
        public static List<Scenario.EName> alwaysOnFlags = new List<Scenario.EName>()
        {
            Scenario.EName.System_EnableMenu_Report_Chapter,
            Scenario.EName.System_EnableMenu_Report_Noise,
            Scenario.EName.System_EnableMenu_Analyze_Board,
            Scenario.EName.System_EnableMenu_Analyze_Memo,
            Scenario.EName.System_EnableMenu_Fashion,
            Scenario.EName.System_EnableMenu_Badge, //Can't be true unless Rindo is initalized
        };

        public static List<Tips.ELabel> alwaysOnTips = new List<Tips.ELabel>()
        {
            Tips.ELabel.Tips_0003, //Battle Tutorial
        };

        public static List<Scenario.EName> alwaysOffFlags = new List<Scenario.EName>()
        {
            Scenario.EName.System_Battle_DisableBadgeDrop
        };

        public static Dictionary<int, Scenario.EName> questReadyFlags = new Dictionary<int, Scenario.EName>()
        {
            {1140055, Scenario.EName.quest_scenario_sub02_ready},  //"W1D4 - Eiji Oji Quest (FP)"
            {1140065, Scenario.EName.quest_scenario_sub04_ready}, //"W1D4 - The Don Quest (FP)"
            {1150095, Scenario.EName.quest_scenario_sub05_ready}, //"W1D5 - The Don Quest (FP)"

            //{"W2D1 Wallet Woes", Scenario.EName.quest_scenario_sub07_ready},
            //{"W2D5 - A Prince possessed", Scenario.EName.quest_scenario_sub14_ready},
        };

        //Current save object
        public static ModSave save = new ModSave();

        //Queue to display pop-up for items we send that otherwise dont give any notification to our player
        public static Queue<ArchipelagoItem> archiItemDisplayQueue = new Queue<ArchipelagoItem>();
        //Are we already processing an item to display?
        public static bool processingArchiItem = false;

        public static ConcurrentQueue<ArchipelagoItem> hintQueue = new ConcurrentQueue<ArchipelagoItem>();

        //Local storage for current newest day in game
        //TODO: Obviously needs rework for Day Rando, likely list of unlocked days?
        public static int furthestDayReached = -1;

        //The actual client object
        public static ArchipelagoClient client = new ArchipelagoClient();

        //State for which "main" scene is currently loaded
        private static bool inBattle = false;
        private static bool inField = false;

        public static RewardSafety rewardSafety = new();
        public static bool lastRewardSafety = false;

        //Whether we are connecting to the server already
        private bool _connecting = false;
        private DateTime _lastConnection = DateTime.MinValue;

        //Current state on whether we can sync local save data
        public static SyncState syncState = SyncState.NoConnection;

        public static ConcurrentQueue<LogMessage> messageQueue = new ConcurrentQueue<LogMessage>();
        public static string currentMessage = "";

        private static Dictionary<int, Dictionary<int, SaveDataBadge.IMyBadge>> currentEquips = new Dictionary<int, Dictionary<int, SaveDataBadge.IMyBadge>>();

        public override void OnInitializeMelon()
        {
            Config.Load(); //Load config with hostname, port, slotname, and password
            NEOTwewyDataManager.Initialize(); //Load data from external jsons
            ImprintDataManager.Initialize();
            ExchangeDataManager.Initialize();

            if (!client.AttemptConnectionSync())
            {
                MelonLogger.Error("Failed to connect to the Archipelago server.");
                MelonLogger.Error("Please check your configuration and restart the game.");
            }
            updateSyncState();

            //Assemble new rewards for every item so archipelago can hand them out
            ArchipelagoData.AssembleNewRewards();
            PigLocator.Initialize();
            
            LoggerInstance.Msg("Initialized.");
        }

        public override void OnUpdate()
        {
            if (!client.IsConnected && !_connecting && (DateTime.Now >= _lastConnection.AddSeconds(60)))
            {//Reconnect to the client if we are no longer connected
                _connecting = true;
                if (!DEBUG) { MelonLogger.Msg("Attempting to reconnect to the Archipelago server..."); }
                _lastConnection = DateTime.Now;
                _ = TryReconnect();
            }

            if (!messageQueue.IsEmpty)
            {
                if (messageQueue.TryDequeue(out LogMessage message))
                {
                    MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Gold, $"[Archipelago] {message}");
                    currentMessage = "";
                    foreach (MessagePart part in message.Parts)
                    {
                        string hexColor = $"#{part.Color.R:X2}{part.Color.G:X2}{part.Color.B:X2}";
                        currentMessage += $"<color={hexColor}>{part.ToString()}</color>";
                    }
                    if (message.ToString().Length > 50)
                    {
                        float modifier = Math.Max(0.7f, 50f / message.ToString().Length);
                        int sizePercentage = (int)(modifier * 100);
                        currentMessage = $"<size={sizePercentage}%>{currentMessage}</size>";
                    }
                    PatchThinkingBoardValueObject.EnqueueMessage(currentMessage);
                }
            }


            if (!inBattle && inField)
            { //Only if the battle scene is not loaded and the field scene is loaded
                if (syncState == SyncState.Connected && initalized)
                {
                    if (client.IsConnected && save.getPendingLocationSize() > 0)
                    {//If we have locations we need to do send to the server
                        long location = save.dequeueLocation().Value;
                        if (client.session.Locations.AllMissingLocations.Contains(location))
                        {
                            client.session.Locations.CompleteLocationChecks([location]);
                        }

                    }

                    if (client.IsConnected && hintQueue.Count > 0)
                    {
                        if (hintQueue.TryDequeue(out ArchipelagoItem item))
                        {
                            if (item is HintOnlyItem hintOnlyItem)
                            {
                                //MelonLogger.Msg($"{hintOnlyItem.location_playerID} {hintOnlyItem.GetHintStatus()} {hintOnlyItem.locationID.Value}");
                                client.session.Hints.CreateHints(hintOnlyItem.location_playerID, hintStatus: hintOnlyItem.GetHintStatus(), locationIds: [hintOnlyItem.locationID.Value]);
                            }
                            else if (item.IsItemFromOurSlot())
                            {
                                //MelonLogger.Msg($"{client.Slot} Attempt to create Hint for {item.location_playerID} {item.locationName} ({item.locationID.Value}) with {item.name} [{item.GetHintStatus()}]");
                                client.session.Hints.CreateHints(item.location_playerID, hintStatus: item.GetHintStatus(), locationIds: [item.locationID.Value]);
                            }
                            else
                            {
                                client.session.Hints.CreateHints(item.location_playerID, locationIds: [item.locationID.Value]);
                            }
                        }
                    }

                    if (client.IsConnected && save.getGoalAchieved())
                    { //Inform the server that we reached our goal
                        client.session.SetGoalAchieved();
                    }
                    if (client.pendingItems.Count > 0)
                    { //If we are to receive items from the client, and have done the work to be able to receive them

                        ProcessPendingItems();
                    } 
                }

                if (DEBUG) { LogEquipment(); }

                if (!initalized && syncState != SyncState.WrongSeed)
                {//Initialize Values on Load/ Start Save
                    initalized = true;

                    furthestDayReached = SaveLoadController.Get<SaveDataField>().GetNewestDateDay();

                    if (ModOptions.soundsurf)
                    {//Enable soundsurf if the option is set
                        alwaysOnFlags.Add(Scenario.EName.System_EnableMusicSync);
                    }
                    if (ModOptions.sns)
                    {
                        SaveDataSkill saveDataSkill = SaveLoadController.Get<SaveDataSkill>();
                        foreach (SkillTree.ELabel tree in Enum.GetValues(typeof(SkillTree.ELabel)))
                        {
                            if ((int)tree < 0) { continue; }
                            GameLocationID gId = new GameLocationID(((long)tree) + 1000);
                            ArchipelagoLocationID archipelagoLocationID = gId.ToArchipelagoLocation(LocationType.SocialNode);

                            if (!saveDataSkill.GetIsHaveMet(tree) && archipelagoLocationID.TryGetItem(out ArchipelagoItem item))
                            {
                                saveDataSkill.SetIsHaveMet(tree, true);
                            }
                        }
                    }

                }

                //TODO: DO we need to do this every frame?
                for (int i = 0; i < alwaysOnFlags.Count; i++)
                {
                    Scenario.EName flag = alwaysOnFlags[i];
                    bool currentValue = SaveLoadController.Get<SaveDataField>().GetScenarioFlag(flag);
                    if (currentValue != true)
                    {
                        SaveLoadController.Get<SaveDataField>().SetScenarioFlag(flag, true);
                        //MelonLogger.Msg($"Set {flag} to true");
                    }
                }
                for (int i = 0; i < alwaysOnTips.Count; i++)
                {
                    bool currentValue = SaveLoadController.Get<SaveDataField>().GetTipsFlag(alwaysOnTips[i]);
                    if (currentValue != true)
                    {
                        SaveLoadController.Get<SaveDataField>().SetTipsFlag(alwaysOnTips[i], true);
                    }  
                }
                for (int i = 0; i < alwaysOffFlags.Count; i++)
                {
                    Scenario.EName flag = alwaysOffFlags[i];
                    bool currentValue = SaveLoadController.Get<SaveDataField>().GetScenarioFlag(flag);
                    if (currentValue != false)
                    {
                        SaveLoadController.Get<SaveDataField>().SetScenarioFlag(flag, false);
                        //MelonLogger.Msg($"Set {flag} to false");
                    }
                }
                foreach(KeyValuePair<int, Scenario.EName> pair in questReadyFlags)
                {
                    //GameLocationID gameID = new GameLocationID(pair.Key);
                    ArchipelagoLocationID locationID = new ArchipelagoLocationID(pair.Key);
                    if(save.TryGetArchipelagoItem(locationID, out ArchipelagoItem item))
                    {//Location exists for us
                        bool currentValue = SaveLoadController.Get<SaveDataField>().GetScenarioFlag(pair.Value);
                        if (save.IsLocationChecked(locationID) && !currentValue)
                        {
                            SaveLoadController.Get<SaveDataField>().SetScenarioFlag(pair.Value, true);
                        }
                        else if(!save.IsLocationChecked(locationID) && currentValue)
                        {
                            SaveLoadController.Get<SaveDataField>().SetScenarioFlag(pair.Value, false);
                        }
                    }
                }

                rewardSafety.safeStatusCheck();
                if (save.getRewardQueueSize() > 0 && !processingArchiItem)
                {//Outside if needed to prevent checking this superflously
                    ProcessRewardQueue();
                }
                if (archiItemDisplayQueue.Count > 0)
                {
                    if (rewardSafety && archiItemDisplayQueue.Count > 0 && !processingArchiItem && FieldManager.Instance.IsMoveStatus())
                    {
                        ProcessNextArchipelagoItem();
                    }
                }
                //Field UI Changes for Messages and "Connection" Text
                if (rewardSafety)
                {
                    FieldInfoUI ui = FieldManager.Instance.GetFieldMapUI<FieldMapUIOperationGuide>().FieldInfoUI;
                    //foreach (Il2CppSystem.Collections.Generic.KeyValuePair<string, Il2CppUI.Utility.UIText> pair in ui.mUITextList)
                    //{
                    //    MelonLogger.Msg($"{pair.Key}: {pair.Value.Text.CurrentText}");
                    //}
                    if (ui.GetUIText("Text_board").Text.CurrentText != currentMessage)
                    {
                        TextMeshProUGUI text = ui.GetUIText("Text_board").Text.m_Text;
                        text.enableAutoSizing = true;
                        ui.SetText("Text_board", currentMessage);
                        text.ForceMeshUpdate();
                    }

                    DifficultyLevel.ELabel difficulty = SaveLoadController.Get<SaveDataBattle>().Difficulty;
                    string difficultyString = $"{difficulty.ToString()} [{syncState.ToString()}]";
                    if (ui.GetUIText("Text_Difficulty_Param").Text.CurrentText != difficultyString)
                    {
                        ui.SetText("Text_Difficulty_Param", difficultyString);
                    }
                }

            }
            if (DEBUG && Input.GetKeyDown(KeyCode.F8))
            {
                MelonLogger.Msg("F8 pressed");
                //save.enqueueReward(new QueuedReward(10205, 1000));//Joli Becot

                //save.enqueueReward(new QueuedReward(31006, 1000)); 

                //SaveLoadController.Get<SaveDataSkill>().SetIsRelationship(SkillTree.ELabel.SPH_m068, true);
                //save.enqueueReward(new QueuedReward(33001, 1000));

                //FieldManagerSkillPatch.ReserveSkillTreeCustom(73);
                //SphereRewardGet.CustomRewardGet(new QueuedReward(60000+41, ItemType.Skill));
                SaveLoadController.Get<SaveDataSkill>().SetIsSkillData(-50, false);
                SaveLoadController.Get<SaveDataSkill>().SetIsSkillData(-51, false);

            }
            if (DEBUG && Input.GetKeyDown(KeyCode.F7))
            {
                MelonLogger.Msg("F7 pressed");

                FieldManagerSkillPatch.ReserveSkillTreeCustom(66);

            }


            if (Input.GetKeyDown(SKIP_DAY_BUTTON) && inField)
            {//This is the button that can be pressed to skip to the end of a already beaten day
                MelonLogger.Msg($"{SKIP_DAY_BUTTON} pressed");

                //Get clear location for the current game day
                int gameDay = SaveLoadController.Get<SaveDataField>().GetScenarioDateDay();
                GameLocationID locationID = ScenarioFlagList.endOfDayFlag.FirstOrDefault(x => x.Value.Item1 == gameDay).Value.Item2;
                ArchipelagoLocationID aLocationID = (ArchipelagoLocationID)ArchipelagoData.GetArchipelagoLocation(locationID, LocationType.ScenarioReward);
                //bool dayLocationReached = save.IsLocationChecked(aLocationID);
                //if (dayLocationReached)
                //{
                //    FieldManager.Instance.m_FieldSequenceComponent.ChangeState(new Action(FieldManager.Instance.m_FieldSequenceComponent.State_NextDayFadeout));
                //}
                //else
                //{
                //    MelonLogger.Msg($"{gameDay} has not yet been beaten");
                //}
                FieldManager.Instance.m_FieldSequenceComponent.ChangeState(new Action(FieldManager.Instance.m_FieldSequenceComponent.State_NextDayFadeout));

            }

            if (DEBUG && Input.GetKeyDown(KeyCode.F6))
            {
                MelonLogger.Msg("F6 pressed");
                save.enqueueReward(new QueuedReward(31000 + (furthestDayReached - 1)));


            }
        }

        public void ProcessPendingItems()
        {
            client.pendingItems.TryDequeue(out PendingItem receivedItem);
            //MelonLogger.Msg($"Received Item: {receivedItem.Item.ItemName} at index {receivedItem.Index}");
            if (receivedItem.Index <= save.getLastItemIndex())
            { // Only receive item with an index higher than the last item we received
                return;
            }
            if (receivedItem.Item.LocationGame == GAME_NAME && receivedItem.Item.Player.Name == Config.Data.slotName)
            {//Make sure to only check our location if the received item is from one of ours
                ArchipelagoLocationID aLocationID = new ArchipelagoLocationID(receivedItem.Item.LocationId);
                LocationType type = ArchipelagoData.GetLocationType(aLocationID);
                GameLocationID gLocationID = ArchipelagoData.GetGameLocation(aLocationID);
                if (save.TryGetArchipelagoItem(aLocationID, out ArchipelagoItem archiItem))
                {
                    if (type == LocationType.ShopGood && save.IsLocationChecked(aLocationID))
                    {//If the location is a shop location
                     //int goodID = (int)archiItem.locationID - (int)NEOConstants.shopLocationIDModifier;
                     //int purchaseCount = SaveLoadController.Get<SaveDataShop>().GetShopGoodsPurchases((ShopGoods.ELabel)goodID);
                        ShopGoods shopGoods = MasterDataBase<ShopGoods>.Get((int)gLocationID.Value);
                        //MelonLogger.Msg($"Item {archiItem.name} Exchange {shopGoods.Exchange} NaturalShop? {archiItem.WorksNaturallyInShop()} NaturalExchange {archiItem.WorksNaturallyInShopExchange()}");
                        if ((shopGoods.Exchange == GoodsExchange.ELabel.Invalid && archiItem.WorksNaturallyInShop()) || archiItem.WorksNaturallyInShopExchange())
                        {
                            //MelonLogger.Msg($"{archiItem.locationName} with {archiItem.name} is not in NON_SHOP_ITEMS or a AllItem");
                            //Don't give the item if the shop can give you the item normally and the location has been checked
                            return;
                        }
                    }

                    if ((type == LocationType.NoiseDrop || type == LocationType.PigDrop) && archiItem.itemType == ItemType.AllItems && save.IsLocationChecked(aLocationID))
                    {
                        //MelonLogger.Msg($"{(int)archiItem.id} {archiItem.name} {archiItem.itemGame}");
                        AllItems itemObject = MasterDataBase<AllItems>.Get((int)archiItem.id);
                        ItemConst.EItemType allItemType = itemObject.ItemType;
                        //MelonLogger.Msg($"{archiItem.name} at {archiItem.locationName} isBadge {itemType == ItemConst.EItemType.Badge} " +
                        //$"count {archiItem.count} archiBadge {archiItem.id != ARCHIPELAGO_ITEM_ID} locationChecked {save.IsLocationChecked(aLocationID)}");
                        if (allItemType == ItemConst.EItemType.Badge && archiItem.id != ARCHIPELAGO_ITEM_ID && archiItem.count == 1)
                        {
                            //MelonLogger.Msg($"{archiItem.name} at {archiItem.locationName} has been gotten normally already");
                            //Don't give the item if it is a badge, not the archipelago badge, has count 1 and has been checked already
                            //In these cases noise / pig drops give you the item normally
                            return;
                        }
                    }
                    if (type == LocationType.DiveReward)
                    {
                        //MelonLogger.Msg($"{archiItem.name} at {archiItem.locationName}" +
                        //    $"count {archiItem.count} archiBadge {archiItem.id != ARCHIPELAGO_ITEM_ID} locationChecked {save.IsLocationChecked(aLocationID)}");
                        ItemType[] displayableItemTypes = [ItemType.AllItems, ItemType.OtherGame];
                        if (displayableItemTypes.Contains(archiItem.itemType) && save.IsLocationChecked(aLocationID))
                        {
                            //MelonLogger.Msg($"{archiItem.name} at {archiItem.locationName} has been gotten normally already");
                            //Dive Reward can display/give AllItem incl. FP & OtherGame naturally
                            return;
                        }
                    }
                    if (type == LocationType.Skill)
                    {
                        Skill skillObject = MasterDataBase<Skill>.Get((int)gLocationID.Value);
                        if (skillObject.ShopReward > 0 && (archiItem.itemType == ItemType.AllItems || archiItem.itemType == ItemType.OtherGame))
                        { //Items from skill "containers" can be gotten normally
                            //MelonLogger.Msg($"{archiItem.name} at {archiItem.locationName} has been gotten normally already");
                            return;
                        }

                    }
                    if(type == LocationType.Struggle)
                    {
                        if ((archiItem.itemType == ItemType.AllItems && archiItem.id != NEOTwewyDataManager.DIVE_FP_ID) || archiItem.itemType == ItemType.OtherGame)
                        {//AllItems (Non-FP) and OtherGame can be gotten normally from struggle rewards
                            //MelonLogger.Msg($"{archiItem.name} at {archiItem.locationName} has been gotten normally already");
                            return;
                        }
                    }
                    //Keywords can never display anything so nothing needed here
                    //PlayerCharacter can never display anything so nothing needed here
                }

            }
            else
            {
                //MelonLogger.Msg($"Received item from {receivedItem.Item.LocationGame} {receivedItem.Item.ItemName}");
            }

            save.enqueueReward(new QueuedReward(receivedItem));
            save.setLastItemIndex(Math.Max(save.getLastItemIndex(), receivedItem.Index));
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            base.OnSceneWasLoaded(buildIndex, sceneName);

            try
            { //Change the current scene states
                //if (DEBUG) { MelonLogger.Msg($"Scene {sceneName} was loaded."); }
                if (sceneName == "Battle")
                { inBattle = true; }
                else if (sceneName == "Field")
                {
                    inField = true;
                    //Assume we are leaving a battle here, since we are in the field scene now
                    rewardSafety.assumeBattle = false;
                    //MelonLogger.Msg($"Assuming battle is over since we are in the field scene now");
                }

            }
            catch (Exception e) { MelonLogger.Msg($"Scene Load {e}"); }
        }

        public override void OnSceneWasUnloaded(int buildIndex, string sceneName)
        {
            base.OnSceneWasUnloaded(buildIndex, sceneName);
            try
            { //Change the current scene states
                //if (DEBUG) { MelonLogger.Msg($"Scene {sceneName} was unloaded."); }
                if (sceneName == "Battle")
                { inBattle = false; }
                else if (sceneName == "Field")
                {
                    inField = false;
                    rewardSafety.assumeBattle = true;
                    //MelonLogger.Msg($"Assuming battle since we are leaving the field scene now");
                }
            }
            catch (Exception e) { MelonLogger.Msg($"Scene Unload {e}"); }
        }

        public override void OnApplicationQuit()
        {
            if (syncState == SyncState.WrongSeed) { return; }
            IconReplacement.RemoveSprites();
            save.Save();

        }

        public static bool CheckUnlockNewChapterEmpty()
        {
            return CheckUnlockNewChapter(0);
        }
        public static bool CheckUnlockNewChapter(int additionalSecretReports = 0)
        {
            if (syncState == SyncState.WrongSeed) { return false; }
            //MelonLogger.Msg($"CheckUnlockNewChapter with {additionalSecretReports} additional secret reports");

            int gameDay = furthestDayReached;
            GameLocationID locationID = ScenarioFlagList.endOfDayFlag.FirstOrDefault(x => x.Value.Item1 == gameDay).Value.Item2;
            ArchipelagoLocationID aLocationID = locationID.ToArchipelagoLocation(LocationType.ScenarioReward);
            bool dayLocationReached = save.IsLocationChecked(aLocationID);
            if (dayLocationReached)
            {
                int collectedSecretReports = CountSecretReports() + additionalSecretReports;
                /**
                 * The main reason the day needs to be finished is because certain things dont work on revisting a day like
                 * - character joins
                 * - vending machine?
                 * 
                 * But this way we can make sure it works because you are guaranteed to trigger the respective 
                 * scenario rewards at least once before finishing the day 1 time!
                **/
                //MelonLogger.Msg($"End Day {gameDay} with {collectedSecretReports} Reports and furthest day {furthestDayReached}");
                if (gameDay <= collectedSecretReports)
                {
                    furthestDayReached++;
                    if (furthestDayReached == 8) { save.setGoalAchieved(true); }
                    return true;
                }
                else
                {
                    //MelonLogger.Msg($"Not Hinted? {!Core.save.IsHintedForDay(furthestDayReached)}");
                    if (ModOptions.secret_report_hints.Count > 0 && !Core.save.IsHintedForDay(furthestDayReached))
                    {
                        List<int> foundReports = GetFoundSecretReports();
                        foreach (KeyValuePair<long, Tuple<long, long, long>> pair in ModOptions.secret_report_hints)
                        {
                            long reportID = pair.Key;
                            if (foundReports.Contains((int)reportID)) { continue; }
                            Core.hintQueue.Enqueue(new HintOnlyItem(reportID, pair.Value.Item2, (int)pair.Value.Item1));
                            Core.save.SetHintedForDay(furthestDayReached);
                            break;
                        }
                    }
                }


            }
            return false;
        }

        public static void CheckEndOfChapterReward(Scenario.EName scenarioFlag, bool value)
        { //Based on certain scenarioFlags trigger the respective end of day location
            if (syncState == SyncState.WrongSeed) { return; }
            if (ScenarioFlagList.endOfDayFlag.ContainsKey(scenarioFlag) && value == true)
            {
                (int day, GameLocationID rewardID) = ScenarioFlagList.endOfDayFlag[scenarioFlag];
                ArchipelagoLocationID archipelagoLocation = ArchipelagoData.GetArchipelagoLocation(rewardID, LocationType.ScenarioReward);
                //Check if custom location contains secret report, if so we want to count as one more day
                int additionalSecretReport = 0;
                //MelonLogger.Msg($"Location {archipelagoLocation} checked? {save.IsLocationChecked(archipelagoLocation)} -> Item? {save.TryGetScenarioRewardItem(rewardID, out ArchipelagoItem sd)} -> {sd.name}");
                if (!save.IsLocationChecked(archipelagoLocation) && save.TryGetArchipelagoItem(archipelagoLocation, out ArchipelagoItem item))
                {
                    //MelonLogger.Msg($"Reward 1st Time {item.IsItemFromOurSlot()} && {item.name} && {item.name.Contains("Secret Report")}");
                    if (item.IsItemFromOurSlot() && item.name.Contains("Secret Report No."))
                    {
                        additionalSecretReport += 1;
                        //MelonLogger.Msg("Manual secret report count in chapter end");
                    }

                }
                save.enqueueLocation(archipelagoLocation);
                CheckUnlockNewChapter(additionalSecretReport);
            }
        }

        public static int CountSecretReports()
        { // Count the currently collected secret reports
            return GetFoundSecretReports().Count;
        }

        public static List<int> GetFoundSecretReports()
        {
            List<int> result = new List<int>();
            SaveDataRecord record = SaveLoadController.Get<SaveDataRecord>();
            if (record == null)
                return result;
            foreach (Book book in MasterDataBase<Book>.Array)
            {
                if (book != null && book.IsSecretReport())
                {
                    if (record.IsGetItem(book.mItemId))
                    {
                        result.Add((int)book.mItemId);
                    }
                }
            }
            return result;
        }

        public static async Task GetArchipelagoData()
        {//Get Locations in our game and what items are in them
            long[] locations = client.session.Locations.AllLocations.ToArray();

            MelonLogger.Msg($"Requesting {locations.Length} locations");

            Dictionary<long, ScoutedItemInfo> items =
                await client.session.Locations.ScoutLocationsAsync(false, locations);

            MelonLogger.Msg($"Received {items.Count} locations");

            save.SaveArchipelagoLocations(items);
        }

        private async Task TryReconnect()
        { //Try to Reconnect to the server asynchronously
            try
            {
                await client.AttemptConnectionAsync();
            }
            catch (Exception e)
            {
                MelonLogger.Error(e);
            }
            finally
            {
                _connecting = false;

                updateSyncState();
            }
        }

        public void updateSyncState()
        {
            if (!client.IsConnected)
            {
                //MelonLogger.Msg("Can#t get server seed");
                syncState = SyncState.NoConnection;
            }
            else if (save.getSeed() == client.session.RoomState.Seed)
            {
                //MelonLogger.Msg("Current Seed does match save file");
                syncState = SyncState.Connected;
            }
            else
            {
                syncState = SyncState.WrongSeed;
                if (save.getSeed() == null)
                {

                    MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, "Current Seed is null");
                }
                else
                {
                    MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, "Current Seed does not match save file");
                }



            }
        }

        private static void ProcessRewardQueue()
        {
            if (rewardSafety && save.getRewardQueueSize() > 0 && syncState != SyncState.WrongSeed)
            {//If rewards are queued and we can trigger a reward pop-up
                QueuedReward rewardToTrigger = save.dequeueReward();
                if (rewardToTrigger.itemType == ItemType.AllItems)
                {
                    FieldManager.Instance.ReserveScenarioReward((ScenarioRewards.ELabel)rewardToTrigger.RewardID(), 1);
                }
                else if (rewardToTrigger.itemType == ItemType.SocialNode)
                {
                    FieldManagerSkillPatch.ReserveSkillTreeCustom(rewardToTrigger.GameID());
                }
                else if (rewardToTrigger.itemType == ItemType.VIP)
                {
                    VIPPatch.TriggerBrandLevelUp(rewardToTrigger);
                }
                else if (rewardToTrigger.itemType == ItemType.Skill)
                {
                    SphereRewardGet.CustomRewardGet(rewardToTrigger);
                } else if (rewardToTrigger.itemType == ItemType.Keyword)
                {
                    PatchFieldManagerImprint.CustomReserveImprintKeyword(rewardToTrigger);
                } else if (rewardToTrigger.itemType == ItemType.PlayerCharacter)
                {
                    //Queue First and trigger later to do join operations at a safe time
                    Core.archiItemDisplayQueue.Enqueue(rewardToTrigger);
                    //PatchScenarioJoinCharacter.TriggerCustomJoin(rewardToTrigger);
                }
                else
                {
                    MelonLogger.Error($"No reward queue handling for item type {rewardToTrigger.itemType} {rewardToTrigger.name}");
                }
                save.Save();
            }
        }

        private static void ProcessNextArchipelagoItem()
        {//TODO Move this to another file

            if (processingArchiItem)
                return;

            if (!FieldManager.Instance.IsPromptStatus() || !FieldManager.Instance.IsMoveStatus() || FieldManager.Instance.IsReserveGetDialog())
                return;

            if (archiItemDisplayQueue.Count == 0)
                return;

            ScenarioFlowManager.Instance.SetUpdateProcess(false);
            FieldManager.Instance.m_FieldPlayer.SetStateFlag(FieldPlayer.EPlayerStateFlag.DisableInput, true);
            processingArchiItem = true;
            FieldManager.Instance.m_IsEvents = true;

            foreach (FieldMapShop shop in FieldManager.Instance.MapManager.FieldMapShopList)
            {
                shop.OnScanMode(true); //Shop Block Icon
                shop.m_FieldUIPrompt.SetShow(false); //Hides the prompt
            }

            ArchipelagoItem item = archiItemDisplayQueue.Dequeue();

            long item_id = item.id;
            

            //MelonLogger.Msg($"Archipelago dialog open call for {item.name} {item.id} {item.itemType} from {item.locationName}");
            if (item.itemType == ItemType.VIP)
            {
                DialogGetUI.OpenVipLevelUpDialog(
                    (Brand.ELabel)item.id,
                    DelegateSupport.ConvertDelegate<Il2CppSystem.Action>(OnArchipelagoUIEnd),
                    DelegateSupport.ConvertDelegate<Il2CppSystem.Action<DialogGetUI>>(OnArchipelagoDialogEnded)
                );
            }
            else if (item.itemType == ItemType.Skill)
            {
                SkillDialogGet.CustomOpenRewardInfoDialog(
                    item,
                    DelegateSupport.ConvertDelegate<Il2CppSystem.Action>(OnArchipelagoUIEnd),
                    DelegateSupport.ConvertDelegate<Il2CppSystem.Action<DialogGetUI>>(OnArchipelagoDialogEnded)
                    );
            } else if(item.itemType == ItemType.PlayerCharacter)
            {
                PatchScenarioJoinCharacter.TriggerCustomJoin(item);
                PatchDialogGetUI.ArchiItemGetDialog(
                    item, 
                    DelegateSupport.ConvertDelegate<Il2CppSystem.Action>(OnArchipelagoUIEnd),
                    DelegateSupport.ConvertDelegate<Il2CppSystem.Action<DialogGetUI>>(OnArchipelagoDialogEnded)
                );
            }
            else
            { //This can only handle items from our locations!
                DialogGetUI.OpenItemGetDialog(
                    (AllItems.ELabel)item_id,
                    -((int)item.locationID.Value), //Gets passed as negative location value to distinguish it from "real" item
                    DelegateSupport.ConvertDelegate<Il2CppSystem.Action>(OnArchipelagoUIEnd),
                    DelegateSupport.ConvertDelegate<Il2CppSystem.Action<DialogGetUI>>(OnArchipelagoDialogEnded)
                );
            }

            
        }

        private static void OnArchipelagoUIEnd()
        {
            //MelonLogger.Msg("Archipelago UI ended");
            processingArchiItem = false;
            FieldManager.Instance.m_FieldPlayer.SetStateFlag(FieldPlayer.EPlayerStateFlag.DisableInput, false);
            ScenarioFlowManager.Instance.SetUpdateProcess(true);
            FieldManager.Instance.m_IsEvents = false;
            foreach (FieldMapShop shop in FieldManager.Instance.MapManager.FieldMapShopList)
            {
                shop.OnScanMode(false);
                shop.m_FieldUIPrompt.SetShow(true);
            }
            //ProcessNextArchipelagoItem();
        }

        private static void OnArchipelagoDialogEnded(DialogGetUI dialog)
        {
            //MelonLogger.Msg("Archipelago dialog ended");
            FieldManager.Instance.CallReserveAutoSave();
        }

        private static void LogEquipment()
        {
            SaveDataEquip saveDataEquip = SaveLoadController.Get<SaveDataEquip>();
            if (currentEquips.Count > 0)
            {
                for (int deck = 0; deck < 3; deck++)
                {
                    for (int slot = 0; slot < 6; slot++)
                    {
                        if (currentEquips[deck][slot] != saveDataEquip.GetEquipBadge(slot, deck))
                        {
                            string total = $"Deck {deck}, Slot {slot}: ";
                            string oldBadge = "";
                            string newBadge = "";


                            var badge = saveDataEquip.GetEquipBadge(slot, deck);


                            if (badge == null)
                            {
                                newBadge += "NULL\n";
                            }
                            else
                            {
                                newBadge += $"Badge ID {badge.Id}";
                                if (badge.Id != Badge.ELabel.Invalid)
                                {
                                    Badge realBadge = MasterDataBase<Badge>.Get((int)badge.Id);

                                    if (realBadge != null)
                                    {
                                        string name = TextManager.GetText(realBadge.ItemName);
                                        newBadge += $" - Badge: {name}";
                                    }
                                    else
                                    {
                                        newBadge += " - Master Badge not found";
                                    }
                                }
                            }

                            if (currentEquips[deck][slot] == null)
                            {
                                oldBadge += "NULL\n";
                            }
                            else
                            {
                                oldBadge += $"Badge ID {currentEquips[deck][slot].Id}";
                                if (badge.Id != Badge.ELabel.Invalid)
                                {
                                    Badge realBadge = MasterDataBase<Badge>.Get((int)currentEquips[deck][slot].Id);

                                    if (realBadge != null)
                                    {
                                        string name = TextManager.GetText(realBadge.ItemName);
                                        oldBadge += $" - Badge: {name}";
                                    }
                                    else
                                    {
                                        oldBadge += " - Master Badge not found";
                                    }
                                }
                            }
                            total += oldBadge + "\n => " + newBadge;
                            currentEquips[deck][slot] = saveDataEquip.GetEquipBadge(slot, deck);
                            //MelonLogger.Msg(total);
                        }

                    }
                }
            }
            else
            {
                for (int deck = 0; deck < 3; deck++)
                {
                    currentEquips[deck] = new Dictionary<int, SaveDataBadge.IMyBadge>();
                    for (int slot = 0; slot < 6; slot++)
                    {
                        currentEquips[deck][slot] = saveDataEquip.GetEquipBadge(slot, deck);
                    }
                }
            }
        }

    }

}