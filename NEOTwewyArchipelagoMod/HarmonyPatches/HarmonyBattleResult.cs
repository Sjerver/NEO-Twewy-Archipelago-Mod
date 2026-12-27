using HarmonyLib;
using Il2Cpp;
using Il2CppHnLib;
using Il2CppMaster;
using Il2CppNoise.Pig;
using Il2CppSystem;
using Il2CppUI;
using Il2CppUI.Battle;
using Il2CppUI.Controller;
using Il2CppUI.Shop;
using Il2CppUI.Utility;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.UI;
using static Il2CppCustomComponents.LinedRectGraphic.LinedRect;
using static Il2CppUI.Report.UINoiseReport;

namespace NEOTwewyArchipelagoMod.HarmonyPatches
{
    [HarmonyPatch(typeof(BattleResultUI))]
    public static class BattleResultUIPatch
    {
        public static Dive.ELabel currentDive = Dive.ELabel.Invalid;

        [HarmonyPostfix]
        [HarmonyPatch("UpdatePrizeList")]
        public static void UpdatePrizeList(BattleResultUI __instance, Dive diveMaster)
        {
            //Dive list
            currentDive = (Dive.ELabel)diveMaster.mId;
            if(__instance.mDivePrizeList is null || __instance.mDivePrizeList.Count == 0)
            {
                return;
            }
            //MelonLogger.Msg($"UpdatePrizeList Postfix {__instance.mDivePrizeList.Count}");
            for (int index = 0; index < __instance.mDivePrizeList.Count; index++)
            {
                BattleResultUI.PrizeInfo prize = __instance.mDivePrizeList[index];
                //MelonLogger.Msg($"{diveMaster.Id} Prize: {prize.PrizeType} - {prize.PrizeStatus} - {prize.CharacterPt} - {prize.Item}");
                // 10401 Prize: CharacterPt - Bronze - 2 - Invalid

                GameLocationID diveRewardID = new(diveMaster.Id + ArchipelagoData.DIVE_RANK_MODIFIER[prize.PrizeStatus]);
                ArchipelagoLocationID locationID = diveRewardID.ToArchipelagoLocation(LocationType.DiveReward);
                if (Core.save.TryGetArchipelagoItem(locationID, out ArchipelagoItem item))
                {
                    //MelonLogger.Msg($"Item {item.name} has been gotten");
                    if (item.id == NEOTwewyDataManager.DIVE_FP_ID)
                    {
                        //MelonLogger.Msg("FP Dive Reward");
                        prize.PrizeType = BattleResultUI.PrizeInfo.Type.CharacterPt;
                        prize.CharacterPt = (int)item.count;
                        prize.Item = AllItems.ELabel.Invalid;
                    } else {
                        //MelonLogger.Msg($"Item Dive Reward {item.id}");
                        prize.PrizeType = BattleResultUI.PrizeInfo.Type.Item;
                        prize.CharacterPt = 0;

                        //Since all items are given twice, use "ArchipelagoItemId"
                        prize.Item = (AllItems.ELabel)Core.ARCHIPELAGO_ITEM_ID;

                    }

                    Core.save.enqueueLocation(locationID);
                }
                //MelonLogger.Msg($"Prize: {prize.Item} <- {prize.PrizeStatus}");
                __instance.mDivePrizeList[index] = prize;
            }


            if(__instance.mNoizePrizeList != null)
            { //Find out if this is blue boss noize? It is not but keep it so we can figure out what it is
                for (int index = 0; index < __instance.mNoizePrizeList.Count; index++)
                {
                    BattleResultUI.PrizeInfo prize = __instance.mNoizePrizeList[index];
                    MelonLogger.Error($"{diveMaster.Id} mNoizePrizeList[{index}] Prize: {prize.PrizeType} - {prize.PrizeStatus} - {prize.CharacterPt} - {prize.Item}");
                }
            }
            
        }

        [HarmonyPrefix]
        [HarmonyPatch("OpenDivePrizeGetDialog")]
        public static void PreOpenDivePrizeGetDialog(BattleResultUI __instance)
        {
            if (currentDive == Dive.ELabel.Invalid)
            {
                return;
            }
            int diveID = (int)currentDive;
            BattleResultUI.PrizeInfo prize = __instance.mDivePrizeList[0];
            GameLocationID diveRewardID = new(diveID + ArchipelagoData.DIVE_RANK_MODIFIER[prize.PrizeStatus]);
            ArchipelagoLocationID locationID = diveRewardID.ToArchipelagoLocation(LocationType.DiveReward);

            if (Core.save.TryGetArchipelagoItem(locationID, out ArchipelagoItem item))
            {
                if(item.id != NEOTwewyDataManager.DIVE_FP_ID)
                {
                    PatchDialogGetUI.currentItem = item;
                }
            }
        }
    }

    [HarmonyPatch(typeof(BattleResultData))]
    public static class BattleResultDataPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch("AddDropInfo")]
        public static bool AddDropInfo(BattleResultData __instance, ref Badge.ELabel badge, int recordID, int difficulty)
        {
            Initialization.InitializeNoiseDrops();

            List<int> PIG_NOISE_REPORT_ID = [57, 60, 59, 58, 61, 66, 65, 63, 64, 62];
            if (PIG_NOISE_REPORT_ID.Contains(recordID)) {
                //if (Core.DEBUG) { MelonLogger.Msg($"PIG detected was Badge {badge} from {recordID} on {difficulty}"); }
                return true; 
            }

            if(recordID == -1)
            {
                return true;
            }

            
            //MelonLogger.Msg($"Originally was Badge {badge} from {recordID} on {difficulty}");
            //Modify drop to what we expect it to be (to catch different versions of the same "record" enemy)
            EnemyReport currentReport = MasterDataBase<EnemyReport>.Get(recordID);
            EnemyData currentData = MasterDataBase<EnemyData>.Get((int)currentReport.mEnemydata);
            badge = currentData.mDrop[difficulty];

            GameLocationID gameID = new(recordID + difficulty * 100);
            ArchipelagoLocationID archiLocation = gameID.ToArchipelagoLocation(LocationType.NoiseDrop);

            //For now just prevent drops entirely to test
            //#TODO Consider moving this to where calc takes place? So we dont trigger "BLING" LotteryDrop
            if (ModOptions.prevent_out_of_logic && !DropRateCalc.DropRateReached(archiLocation)) { return false; }
            Core.save.enqueueLocation(archiLocation);
            return true;
            
        }
    }

    //BattleDropItemManager
    [HarmonyPatch(typeof(BattleDropItemManager))]
    public static class BattleDropItemManagerPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch("SetDropPig")]
        public static void PreSetDropPig(EnemyBase enemy, DifficultyLevel.ELabel dropDifficulty,ref Badge.ELabel badge)
        {
            Initialization.InitializePigDrops();
            
            //MelonLogger.Msg($"Pig ID : {PigManager.PigManagerInstance.Pigdata.Id} Pig Drop: {PigManager.PigManagerInstance.Pigdata.Drop}");
            PigData pigData = MasterDataBase<PigData>.Get((int)PigManager.PigManagerInstance.Pigdata.Id);
            badge = pigData.mDrop;

            GameLocationID gameID = new(pigData.mId);
            ArchipelagoLocationID archiLocation = gameID.ToArchipelagoLocation(LocationType.PigDrop);

            //if (Core.save.TryGetArchipelagoItem(archiLocation, out ArchipelagoItem actualItem))
            //{
            //    //MelonLogger.Msg($"Pig ID : {PigManager.PigManagerInstance.Pigdata.Id} Pig Drop: {PigManager.PigManagerInstance.Pigdata.Drop}");
            //    if (actualItem.id == Core.ARCHIPELAGO_ITEM_ID && !Core.save.IsLocationChecked(archiLocation))
            //    {
            //        Core.archiItemDisplayQueue.Enqueue(actualItem);
            //    }

            //}
            Core.save.enqueueLocation(archiLocation);
        }

        [HarmonyPrefix]
        [HarmonyPatch("SetDrop")]
        public static void PreSetDrop(ref EnemyBase enemy, DifficultyLevel.ELabel dropDifficulty)
        {
            Initialization.InitializePigDrops();
            Badge.ELabel badge;
            //MelonLogger.Msg($"Item Drop from enemy {enemy.EnemyDataId}");
            if (PigLocator.TryGetArchiId(new GameLocationID(enemy.EnemyDataId), out ArchipelagoLocationID archiLocation)){
                //MelonLogger.Msg($"Got Archi Id for {enemy.EnemyDataId}");
                if (Core.save.TryGetArchipelagoItem(archiLocation, out ArchipelagoItem item))
                {
                    //MelonLogger.Msg($"Got Archi Item for {item.locationName}");
                    Core.save.enqueueLocation(archiLocation);
                    if (item.itemType != ItemType.AllItems)
                    {
                        badge = UIUtility.GetBadgeLabel(MasterDataBase<AllItems>.Get((int)Core.ARCHIPELAGO_ITEM_ID));
                    } else
                    {
                        AllItems itemObject = MasterDataBase<AllItems>.Get((int)item.id);
                        ItemConst.EItemType itemType = itemObject.ItemType;

                        if (itemType != ItemConst.EItemType.Badge || item.count > 1)
                        { //Replace with Archpelago item

                            badge = UIUtility.GetBadgeLabel(MasterDataBase<AllItems>.Get((int)Core.ARCHIPELAGO_ITEM_ID));
                        }
                        else
                        { //Use the real badge

                            badge = UIUtility.GetBadgeLabel(itemObject);
                        }
                    }
                    for(int i = 0; i < enemy.EnemyDataMD.mDrop.Length; i++)
                    {
                        enemy.EnemyDataMD.mDrop[i] = badge;
                    }
                }

            }

        }

    }

    [HarmonyPatch(typeof(BattleResultDropScrollController))]
    public static class BattleResultDropScrollControllerPatch
    {

        public static Dictionary<int, ArchipelagoItem> archiItems = new Dictionary<int, ArchipelagoItem>();
        
        [HarmonyPatch("OnAwake")]
        [HarmonyPostfix]
        public static void PostOnAwake(BattleResultDropScrollController __instance)
        {
            //MelonLogger.Msg("PostOnAwake");
            UISpriteBankPatch.ResetLoader();
            archiItems = new Dictionary<int, ArchipelagoItem>();
            __instance.mDropList = new Il2CppSystem.Collections.Generic.List<BattleResultDropScrollController.DropData>();
            Dictionary<ArchipelagoItem, System.Tuple<int, bool>> dropDict = new Dictionary<ArchipelagoItem, System.Tuple<int, bool>>();
            Dictionary<Badge.ELabel, System.Tuple<int, bool>> vanillaDict = new Dictionary<Badge.ELabel, System.Tuple<int, bool>>();

            //Is it a pig fight?
            PigData pigData = null;
            List<int> PIG_NOISE_REPORT_ID = [57, 60, 59, 58, 61, 66, 65, 63, 64, 62];
            PigManager pigManager = PigManager.PigManagerInstance;
            if (pigManager != null)
            {
                 pigData = MasterDataBase<PigData>.Get((int)PigManager.PigManagerInstance.Pigdata.Id);
            }
            //Fuya Pig is not in pigData and an exception via "PigLocator.TryGetArchiID of the actual enemy id not the record!
            bool fuuyaPig = false;
            if (BattleResultData.Instance.mEnemyDestroyCountTable.ContainsKey(EnemyData.EName.PigGoldFuuya00ED)){
                fuuyaPig = true;
            }
           

            SaveDataRecord saveDataRecord = SaveLoadController.Get<SaveDataRecord>();
            foreach (BattleDropItemManager.DropItemInfo dropInfo in BattleResultData.Instance.GetDropList())
            {
                //MelonLogger.Msg($"DropInfo: {dropInfo.mBadge} {dropInfo.mRecordID} {dropInfo.mRecordDifficulty}");
                
                //Is badge collected for the first time?
                bool isNew = true;
                Badge badge = MasterDataBase<Badge>.Get((int)dropInfo.mBadge);
                if (badge == null || saveDataRecord == null) { continue; }
                AllItems.ELabel mItemId = badge.mItemId;
                if (saveDataRecord.IsGetItem(mItemId))
                {
                    isNew = false;
                }

                //Assume Noise drop at first
                GameLocationID gameID = new(dropInfo.mRecordID + dropInfo.mRecordDifficulty * 100);
                ArchipelagoLocationID archiLocation = gameID.ToArchipelagoLocation(LocationType.NoiseDrop);
                //Or pig after all?
                if (fuuyaPig && dropInfo.mRecordID == -1)
                {
                    PigLocator.TryGetArchiId(new GameLocationID((int)EnemyData.EName.PigGoldFuuya00ED), out archiLocation);
                }
                else if (pigData is not null)
                {
                    //if (Core.DEBUG) { MelonLogger.Msg($"PIG detected was Badge {badge} from {recordID} on {difficulty}"); }
                    gameID = new(pigData.mId);
                    archiLocation = gameID.ToArchipelagoLocation(LocationType.PigDrop);
                } else if(dropInfo.mRecordID == -1 && pigData == null) { MelonLogger.Msg("Not Fuuya && Record ID -1 && is not Pig"); continue; }


                //If Archipelago Item exists store that
                if (Core.save.TryGetArchipelagoItem(archiLocation, out ArchipelagoItem item))
                {
                    if (dropDict.TryGetValue(item, out System.Tuple<int, bool> pair))
                    {
                        System.Tuple<int, bool> newTuple = new System.Tuple<int, bool>(pair.Item1 + 1, pair.Item2);
                        dropDict[item] = newTuple;
                    }
                    else
                    {
                        System.Tuple<int, bool> newTuple = new System.Tuple<int, bool>(1, isNew);
                        dropDict[item] = newTuple;
                    }
                }
                else //Store just what badge we got!
                {
                    if (vanillaDict.TryGetValue(dropInfo.mBadge, out System.Tuple<int, bool> pair))
                    {
                        System.Tuple<int, bool> newTuple = new System.Tuple<int, bool>(pair.Item1 + 1, pair.Item2);
                        vanillaDict[dropInfo.mBadge] = newTuple;
                    }
                    else
                    {
                        System.Tuple<int, bool> newTuple = new System.Tuple<int, bool>(1, isNew);
                        vanillaDict[dropInfo.mBadge] = newTuple;
                    }
                }
                         
            }
            //Iterate through all Archipelago Items and add them to special list!
            int index = 0;
            foreach(KeyValuePair<ArchipelagoItem, System.Tuple<int, bool>> pair in dropDict)
            {
                Badge.ELabel badgeLabel = (Badge.ELabel)Core.ARCHIPELAGO_ITEM_ID;
                if(pair.Key.itemType == ItemType.AllItems)
                {
                    AllItems item = MasterDataBase<AllItems>.Get((int)pair.Key.id);
                    if(item.ItemType == ItemConst.EItemType.Badge)
                    {
                        badgeLabel = UIUtility.GetBadgeLabel(item);
                    }
                }
                BattleResultDropScrollController.DropData dropData = new BattleResultDropScrollController.DropData(badgeLabel, pair.Value.Item1, pair.Value.Item2);
                archiItems[index] = pair.Key;
                index++;
                //MelonLogger.Msg($"DropData Archipelago: {dropData.Badge} {dropData.Count} {dropData.IsNew}");
                __instance.mDropList.Add(dropData);
            }
            //Add all vanilla badges
            foreach (KeyValuePair<Badge.ELabel, System.Tuple<int, bool>> pair in vanillaDict)
            {
                BattleResultDropScrollController.DropData dropData = new BattleResultDropScrollController.DropData((Badge.ELabel)pair.Key, pair.Value.Item1, pair.Value.Item2);
                //MelonLogger.Msg($"DropData Non-Archi: {dropData.Badge} {dropData.Count} {dropData.IsNew}");
                __instance.mDropList.Add(dropData);
            }

        }

        [HarmonyPatch("UpdateScrollObjectDetail")]
        [HarmonyPrefix]
        public static void PreUpdateScrollObjectDetail(BattleResultDropScrollController __instance, UISelectObject obj, int dataID)
        {
            //MelonLogger.Msg($"UpdateScrollObjectDetail {dataID}");
            if (__instance.mDropList.Count > 0 && __instance.mDropList.Count > dataID) {
                
                if(archiItems.TryGetValue(dataID, out ArchipelagoItem item))
                {//If we have an archi item store it
                    BattleResultDropScrollObjectPatch.current_drop = item;
                }
                else
                {
                    BattleResultDropScrollObjectPatch.current_drop = null;
                }
            }
        }
    }

    [HarmonyPatch(typeof(BattleResultDropScrollObject))]
    public static class BattleResultDropScrollObjectPatch
    {
        public static ArchipelagoItem current_drop = null;

        [HarmonyPostfix]
        [HarmonyPatch("SetParam")]
        public static void PostSetParam(BattleResultDropScrollObject __instance, ItemUIInfo info,bool isAutoExchange,bool isAnimUpdate,BattleResultUI inBase,bool isNew)
        {
            //MelonLogger.Msg($"PostSetParam {info}");
            if (current_drop != null)
            {
                //MelonLogger.Msg($"{current_drop}");
                __instance.SetText("BadgeName", current_drop.name);
                
                //Special behaviour for ArchipelagoItems from our game!
                if (current_drop.IsItemFromOurSlot())
                {
                    Image oldImage = __instance.mBadge.mBadgeImage;
                    IconReplacement.SetCustomSprite(current_drop, oldImage, image => SetImage(__instance, image));
                    __instance.SetText("No", current_drop.locationName);

                } else
                {
                    __instance.SetText("No", current_drop.player);
                }
            }
            current_drop = null;
        }

        public static void SetImage(BattleResultDropScrollObject __instance, Image image)
        {
            __instance.mBadge.mBadgeImage = image;
        }
    }
}
