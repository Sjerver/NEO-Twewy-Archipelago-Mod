using Il2CppMaster;
using Il2CppUI.Utility;
using MelonLoader;
using NEOTwewyArchipelagoMod.HarmonyPatches;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Il2CppCustomComponents.LinedRectGraphic.LinedRect;
using static MelonLoader.MelonLogger;

namespace NEOTwewyArchipelagoMod
{
    public static class Initialization
    {
        private static bool __noiseDropInitialized = false;
        private static bool __shopGoodsInitialized = false;
        private static bool __pigInitialized = false;
        private static bool __snsPointsInitialized = false;
        private static bool __struggleInitialized = false;

        public static bool isSynced() { return Core.syncState != SyncState.WrongSeed; }

        public static void InitializeAll()
        {
            InitializeNoiseDrops();
            InitializeShopGoods();
            InitializePigDrops();
            InitializeSNSPoints();
            InitializeStruggle();
            IconReplacement.ExtractSprites();
        }

        public static void InitializeNoiseDrops()
        {
            if (!__noiseDropInitialized && isSynced())
            {
                var enemyDataArray = MasterDataBase<EnemyData>.Array;
                var recordArray = MasterDataBase<EnemyReport>.Array;

                foreach (EnemyReport enemyReport in recordArray)
                {
                    List<int> enemyDataIds = new List<int>();
                    enemyDataIds.Add((int)enemyReport.mEnemydata);


                    foreach (EnemyData enemyData in enemyDataArray)
                    {
                        if (!enemyDataIds.Contains((int)enemyData.mId)) continue;

                        for (int index = 0; index < enemyData.mDrop.Count; index++)
                        {
                            GameLocationID dropID = new(enemyReport.mId + index * 100);
                            ArchipelagoLocationID locationID = dropID.ToArchipelagoLocation(LocationType.NoiseDrop);

                            if (Core.save.TryGetArchipelagoItem(locationID, out var item))
                            {
                                //MelonLogger.Msg($"{item.locationName} contains {item.name} / {item.id} used to be {enemyData.mDrop[index]} ");
                                if (item.itemType != ItemType.AllItems)
                                {
                                    enemyData.mDrop[index] = UIUtility.GetBadgeLabel(MasterDataBase<AllItems>.Get((int)Core.ARCHIPELAGO_ITEM_ID));
                                    continue;
                                }
                                AllItems itemObject = MasterDataBase<AllItems>.Get((int)item.id);
                                ItemConst.EItemType itemType = itemObject.ItemType;

                                if (itemType != ItemConst.EItemType.Badge || item.count > 1)
                                { //Replace with Archpelago item

                                    enemyData.mDrop[index] = UIUtility.GetBadgeLabel(MasterDataBase<AllItems>.Get((int)Core.ARCHIPELAGO_ITEM_ID));
                                }
                                else
                                { //Use the real badge

                                    enemyData.mDrop[index] = UIUtility.GetBadgeLabel(itemObject);
                                }
                            }

                        }
                    }
                }
                __noiseDropInitialized = true;
            }
        }

        public static void InitializeShopGoods()
        {
            if (__shopGoodsInitialized || !isSynced())
                return;

            __shopGoodsInitialized = true;
            //MelonLogger.Msg($"Creating shop UI data {dataID}");
            var goods = MasterDataBase<ShopGoods>.Array;
            //MelonLogger.Msg($"ShopGoods loaded: {goods.Length}");
            foreach (ShopGoods good in goods)
            {
                GameLocationID gameLocationID = new GameLocationID(good.mId);
                if (Core.save.TryGetArchipelagoItem(gameLocationID.ToArchipelagoLocation(LocationType.ShopGood), out ArchipelagoItem archiItem))
                {//If the shop good is an location
                    //if (Core.DEBUG) { MelonLogger.Msg($"At {archiItem.locationName} replaced {good.mItem} with {archiItem.name} "); }
                    if ((good.Exchange == GoodsExchange.ELabel.Invalid && archiItem.WorksNaturallyInShop()) || archiItem.WorksNaturallyInShopExchange())
                    {
                        good.mItem = (AllItems.ELabel)archiItem.id;
                    }
                    else
                    {//Certain items need to be handled via archipelago
                        good.mItem = (AllItems.ELabel)Core.ARCHIPELAGO_ITEM_ID;
                        
                    }
                    var exchanges = MasterDataBase<GoodsExchange>.Array;
                    if (good.Exchange != GoodsExchange.ELabel.Invalid)
                    { //Multiply items needed for exchanges that you usually do multiple times
                        //MelonLogger.Msg($"Pre loop for {(int)good.Exchange}: ItemCount{exchanges[(int)good.Exchange].ItemCount.Count} Items{exchanges[(int)good.Exchange].mItem.Count}");
                        for (int i = 0; i < exchanges[(int)good.Exchange].mItem.Count; i++)
                        {
                            //MelonLogger.Msg($"Start loop for {i}");
                            int material = (int)exchanges[(int)good.Exchange].mItem[i];
                            int materialCount = exchanges[(int)good.Exchange].mItemCount[i];
                            //MelonLogger.Msg($"{i} < {exchanges[(int)good.Exchange].ItemCount.Count}");

                            int newValue = Math.Max(materialCount, ExchangeDataManager.GetExchangeMaterialRequired((int)good.Exchange, material));
                            newValue *= ExchangeDataManager.GetExchangeMultiplier((int)good.Exchange);
                            //MelonLogger.Msg($"{(int)good.Exchange} {material}: {materialCount}-> {newValue}");
                            exchanges[(int)good.Exchange].mItemCount[i] = newValue;
                            //MelonLogger.Msg($"End loop for {i}");
                        }
                    }

                    AllItems itemObject = MasterDataBase<AllItems>.Get((int)good.mItem);
                    //MelonLogger.Msg($"ItemObject {itemObject}");
                    ItemConst.EItemType itemType = itemObject.ItemType;
                    //MelonLogger.Msg($"itemType {itemType}");
                    int[] itemCount = [1, 1, 1, 1];
                    good.mItemCount[0] = itemCount[0]; good.mItemCount[1] = itemCount[1]; good.mItemCount[2] = itemCount[2]; good.mItemCount[3] = itemCount[3];
                    //if (Core.DEBUG) { MelonLogger.Msg($"itemCount  = [{good.mItemCount[0]},{good.mItemCount[1]},{good.mItemCount[2]},{good.mItemCount[3]},"); }
                }
            }
        }

        public static void InitializePigDrops()
        {
            if (__pigInitialized || !isSynced())
                return;

            PigLocator.Initialize();

            var pigDataArray = MasterDataBase<PigData>.Array;

            foreach (PigData pigData in pigDataArray)
            {
                //MelonLogger.Msg($"gameID {pigData.mId}");
                GameLocationID gameLocationID = new GameLocationID(pigData.mId);

                ArchipelagoLocationID archipelagoLocationId;
                try
                {
                    archipelagoLocationId = gameLocationID.ToArchipelagoLocation(LocationType.PigDrop);
                }
                catch
                {
                    continue;
                }

                if (Core.save.TryGetArchipelagoItem(archipelagoLocationId, out ArchipelagoItem item))
                {
                    //MelonLogger.Msg($"gameID {gameLocationID} archiID {item.locationID} newItem {item.name}");

                    if (item.itemType != ItemType.AllItems)
                    {
                        pigData.mDrop = UIUtility.GetBadgeLabel(MasterDataBase<AllItems>.Get((int)Core.ARCHIPELAGO_ITEM_ID));
                        continue;
                    }

                    AllItems itemObject = MasterDataBase<AllItems>.Get((int)item.id);
                    ItemConst.EItemType itemType = itemObject.ItemType;

                    if (itemType != ItemConst.EItemType.Badge || item.count > 1)
                    { //Replace with Archpelago item

                        pigData.mDrop = UIUtility.GetBadgeLabel(MasterDataBase<AllItems>.Get((int)Core.ARCHIPELAGO_ITEM_ID));
                    }
                    else
                    { //Use the real badge

                        pigData.mDrop = UIUtility.GetBadgeLabel(itemObject);
                    }
                }

            }
            __pigInitialized = true;
        }

        public static void InitializeSNSPoints()
        {
            if (!__snsPointsInitialized && isSynced())
            {
                __snsPointsInitialized = true;
                //MelonLogger.Msg($"Creating shop UI data {dataID}");
                var skills = MasterDataBase<Skill>.Array;

                var skillTrees = MasterDataBase<SkillTree>.Array;
                foreach (SkillTree skillTree in skillTrees)
                {
                    if(skillTree.mSkill == Skill.ELabel.Invalid) { continue; }
                    Skill skill = MasterDataBase<Skill>.Get((int)skillTree.mSkill);
                    if(skill.Name == "SKL_Name_0033")
                    { //Restaurants should only require one visit otherwise they can be grindy
                        skillTree.mReleaseValue = 1;
                    }
                }
                

                foreach (Skill skill in skills)
                {
                    GameLocationID gameLocationID = new GameLocationID(skill.Id);
                    ArchipelagoLocationID archipelagoLocationID = gameLocationID.ToArchipelagoLocation(LocationType.Skill);

                    if (ModOptions.fp_costs.TryGetValue((int)archipelagoLocationID.Value, out int fp))
                    {
                        skill.mPoint = fp;
                    }
                    //if(Core.DEBUG) { skill.mPoint = 1; }




                    //Also initialize "container" rewards
                    if (!archipelagoLocationID.TryGetItem(out ArchipelagoItem item)) { continue; }
                    if (skill.mShopReward != AllItems.ELabel.Invalid)
                    {

                        if (item.itemType != ItemType.AllItems || item.count > 1)
                        {
                            skill.mShopReward = (AllItems.ELabel)Core.ARCHIPELAGO_ITEM_ID;
                            continue;
                        }
                        else
                        {
                            skill.mShopReward = (AllItems.ELabel)item.id;
                        }

                    }
                }
            }
        }

        public static void InitializeStruggle()
        {
            if (!__struggleInitialized && isSynced())
            {
                __struggleInitialized = true;
                var struggles = MasterDataBase<StruggleRewards>.Array;
                foreach (StruggleRewards struggle in struggles)
                {
                    var rewards = struggle.mReward1st;
                    for (int i = 0; i < rewards.Length; i++)
                    {
                        //Change Points to be percentage of the original value
                        double percentage = ModOptions.scramble_points / 100;
                        struggle.mPoint[i] = (int)Math.Round(((double)struggle.mPoint[i] * percentage) /100d) * 100;
                        
                        if (Core.DEBUG) {
                            MelonLogger.Msg($"Struggle {struggle.mId} reward {i} points changed to {struggle.mPoint[i]}");
                            struggle.mPoint[i] = 1 * (4 - i); 
                        }

                        //Archipelago item initialization
                        GameLocationID gameLocationID = new GameLocationID(struggle.mId * 10 + i);
                        ArchipelagoLocationID archipelagoLocationID = gameLocationID.ToArchipelagoLocation(LocationType.Struggle);

                        if(Core.save.TryGetArchipelagoItem(archipelagoLocationID, out ArchipelagoItem item))
                        {
                            if (item.itemType != ItemType.AllItems || item.id == NEOTwewyDataManager.DIVE_FP_ID)
                            { //Does that cover FP?
                                struggle.mReward1st[i] = (AllItems.ELabel)Core.ARCHIPELAGO_ITEM_ID;
                                struggle.mReward1stCount[i] = 1;
                            }
                            else
                            {
                                struggle.mReward1st[i] = (AllItems.ELabel)item.id;
                                struggle.mReward1stCount[i] = (int)item.count;
                            }
                        }
                    }
                }
            }
        }
    }
}
