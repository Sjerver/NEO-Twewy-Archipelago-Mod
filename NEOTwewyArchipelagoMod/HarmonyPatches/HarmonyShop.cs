using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;
using HarmonyLib;
using Il2Cpp;
using Il2CppHnLib;
using Il2CppInterop.Runtime;
using Il2CppMaster;
using Il2CppSteamworks;
using Il2CppUI;
using Il2CppUI.Controller;
using Il2CppUI.MainMenu;
using Il2CppUI.MainMenu.Badge;
using Il2CppUI.Panel;
using Il2CppUI.Shop;
using Il2CppUI.Utility;
using JetBrains.Annotations;
using MelonLoader;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using static Il2Cpp.SaveDataBadge;
using static Il2Cpp.SaveDataShop;
using static Il2CppTMPro.SpriteAssetUtilities.TexturePacker;
using static MelonLoader.MelonLogger;

namespace NEOTwewyArchipelagoMod.HarmonyPatches
{
    [HarmonyPatch(typeof(ShopScrollController))]
    public static class ShopScrollControllerPatch
    {

        public static ShopScrollController ShopScrollControllerInstance { get; private set; }

        [HarmonyPrefix]
        [HarmonyPatch("CreateUIInfoData")]
        public static void Prefix(ShopScrollController __instance, ref int dataID)
        {
            ShopScrollControllerInstance = __instance;
            UISpriteBankPatch.ResetLoader();
            Initialization.InitializeShopGoods();
        }

        [HarmonyPrefix]
        [HarmonyPatch("Purchace")]
        public static void PrePurchase(ShopScrollController __instance, int purchaseCount)
        {
            //!Core.save.getCheckedLocations().Contains((long)__0)
            ShopItemUIInfo shopInfo = __instance.GetSelectUIInfo<ShopItemUIInfo>();
            //if (Core.DEBUG) { MelonLogger.Msg($"ShopGoods ID: {shopInfo.mMasterShopGoods.mId} with {shopInfo.mMasterShopGoods.mItem}"); }

            GameLocationID gamelocationID = new GameLocationID(shopInfo.mMasterShopGoods.mId);
            ArchipelagoLocationID archiLocation = gamelocationID.ToArchipelagoLocation(LocationType.ShopGood);
            Core.save.enqueueLocation(archiLocation);
        }

        [HarmonyPrefix]
        [HarmonyPatch("Exchanges")]
        public static void PreExchanges(ShopScrollController __instance, int exchangesCount)
        {
            //!Core.save.getCheckedLocations().Contains((long)__0)
            ShopItemUIInfo shopInfo = __instance.GetSelectUIInfo<ShopItemUIInfo>();
            //if (Core.DEBUG) { MelonLogger.Msg($"ShopGoods ID: {shopInfo.mMasterShopGoods.mId} with {shopInfo.mMasterShopGoods.mItem}"); }

            GameLocationID gamelocationID = new GameLocationID(shopInfo.mMasterShopGoods.mId);
            ArchipelagoLocationID archiLocation = gamelocationID.ToArchipelagoLocation(LocationType.ShopGood);
            Core.save.enqueueLocation(archiLocation);

            SaveDataBadgeRemovalPatch.noLossMode = true;
        }

        [HarmonyPostfix]
        [HarmonyPatch("Exchanges")]
        public static void PostExchanges(ShopScrollController __instance, int exchangesCount)
        {
            SaveDataBadgeRemovalPatch.noLossMode = false;
        }
    }

    [HarmonyPatch(typeof(ShopItemUIInfo))]
    public static class ShopItemUIInfoPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch("UpdateParam")] //Modify whether an item is "sold out"
        public static void SoldOut(ShopItemUIInfo __instance)
        {
            GameLocationID gamelocationID = new GameLocationID(__instance.mMasterShopGoods.mId);
            ArchipelagoLocationID archiLocation = gamelocationID.ToArchipelagoLocation(LocationType.ShopGood);
            if(!Core.save.TryGetArchipelagoItem(archiLocation, out ArchipelagoItem archiItem))
            {
                return;
            }
            int timesBoughtGood;
            if (__instance.mMasterShopGoods.Exchange != GoodsExchange.ELabel.Invalid)
            {
                timesBoughtGood = SaveLoadController.Get<SaveDataShop>().GetShopGoodsExchanges((ShopGoods.ELabel)__instance.mMasterShopGoods.mId);
            } else
            {
                timesBoughtGood = SaveLoadController.Get<SaveDataShop>().GetShopGoodsPurchases((ShopGoods.ELabel)__instance.mMasterShopGoods.mId);
            }
            int itemCountNow = __instance.mMasterShopGoods.GetItemCountNow();
            __instance.IsSoldOut = timesBoughtGood >= itemCountNow;
            //__instance.IsSoldOut = Core.save.IsLocationChecked(archiLocation);
           
        }
    }
    //----------------------------------------------------------------------------------------------------------------
    //Dialog Amount Handling!
    //---------------------------------------------------------------------------------------------------------------

    [HarmonyPatch(typeof(ShopBuySaleDialog))]
    public static class ShopBuySaleDialogPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch("Initialize")]
        public static void Initialize(ShopBuySaleDialog __instance, int price,ref int maxCount, bool isSale)
        {
            int newMaxCount = maxCount;
            if (ShopDescriptionControllerPatch.CurrentShopGoods != null && !isSale)
            {//Do we have a current shop good saved and is the maxCount 0
                //MelonLogger.Msg($"Purchase Mode {maxCount}");
                int timesBoughtGood = SaveLoadController.Get<SaveDataShop>().GetShopGoodsExchanges((ShopGoods.ELabel)ShopDescriptionControllerPatch.CurrentShopGoods.Id);
                int itemCountNow = ShopDescriptionControllerPatch.CurrentShopGoods.GetItemCountNow();
                newMaxCount = Math.Max(0, itemCountNow - timesBoughtGood);

            } else if (ShopDescriptionControllerPatch.CurrentItemInfo != null)
            {//How many can we sell if the item is an exchange item?
                //MelonLogger.Msg($"SellMode {maxCount} {ShopDescriptionControllerPatch.CurrentItemInfo.GetItemNameText()}");
                int itemId = (int)ShopDescriptionControllerPatch.CurrentItemInfo.AllItems.Id;
                AllItems allitem = ShopDescriptionControllerPatch.CurrentItemInfo.AllItems;
                Badge badge = ShopDescriptionControllerPatch.CurrentItemInfo.GetBadge();

                SaveDataBadge saveData = SaveLoadController.Get<SaveDataBadge>();
                int currentBadgeCount = saveData.mBadgeKindCountList[(int)UIUtility.GetBadge(allitem).Id];
                
                //How many are equipped
                SaveDataEquip saveDataEquip = SaveLoadController.Get<SaveDataEquip>();
                SaveDataBadge.IMyBadge myBadge = ShopDescriptionControllerPatch.CurrentItemInfo.mSaveBadge;
                //Always Invalid because this itemInfo doesnt know only the one in the scrollObject
                //MelonLogger.Msg(saveDataEquip.GetEquipBadgeDeck(myBadge));

                for (int deck = 0; deck < 3; deck++)
                {
                    for (int slot = 0; slot < 6; slot++)
                    {
                        myBadge = saveDataEquip.GetEquipBadge(slot, deck);
                        if (myBadge == null || badge == null)
                        {
                            continue;
                        }
                        if(myBadge.Id == (Badge.ELabel)badge.Id)
                        {
                            //Reduce count for every equipped instance
                            //MelonLogger.Msg($"Reduce Deck {currentBadgeCount} {-1} => {Math.Max(0, currentBadgeCount - 1)}");
                            currentBadgeCount = Math.Max(0, currentBadgeCount - 1);
                        }
                    }
                }
                newMaxCount = Math.Max(0, currentBadgeCount);


                if (ExchangeDataManager.TryGetExchangeItemMinimalCount(itemId, out int countNeeded))
                { //Only badges ever needed for Exchange input

                    //MelonLogger.Msg($"Reduce Exchange {currentBadgeCount} {countNeeded} => {Math.Max(0, currentBadgeCount - countNeeded)}");
                    newMaxCount = Math.Max(0, currentBadgeCount - countNeeded);
                } else
                { //How many can we sell if it is not an exchange item
                    
                    if (badge is not null)
                    {
                        bool gotName = NEOTwewyDataManager.TryGetName((int)badge.ItemId, ItemType.AllItems, out string name);
                        if (ModOptions.pin_classification.TryGetValue(name, out int classification))
                        {
                            //MelonLogger.Msg($"Reduce Prog {currentBadgeCount} {-1} => {Math.Max(0, currentBadgeCount - 1)}");
                            newMaxCount = Math.Max(0, currentBadgeCount - 1);
                        }
                    }
                    
                }
                
            }
            //MelonLogger.Msg($"{maxCount} => {newMaxCount}");
            maxCount = newMaxCount;
            //MelonLogger.Msg($"ShopBuySaleDialog Initialize price={price} max={maxCount} sale={isSale}");
        }
    }

    [HarmonyPatch(typeof(ShopTradeDialog))]
    public static class ShopTradeDialogPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch("Initialize")]
        public static void Initialize(ShopTradeDialog __instance, GoodsExchange GoodsExchange,ref int maxCount)
        {
            //MelonLogger.Msg($"Trade Mode {maxCount}");
            if (ShopDescriptionControllerPatch.CurrentShopGoods != null)
            {//Do we have a current shop good saved and is the maxCount 0
                int timesBoughtGood = SaveLoadController.Get<SaveDataShop>().GetShopGoodsExchanges((ShopGoods.ELabel)ShopDescriptionControllerPatch.CurrentShopGoods.Id);
                int itemCountNow = ShopDescriptionControllerPatch.CurrentShopGoods.GetItemCountNow();
                //MelonLogger.Msg($" {itemCountNow} - {timesBoughtGood}");
                maxCount = Math.Max(0, itemCountNow - timesBoughtGood);
            }
            //MelonLogger.Msg($"New max={maxCount}");
        }
    }

    //----------------------------------------------------------------------------------------------------------------
    //Description Controller
    //---------------------------------------------------------------------------------------------------------------

    [HarmonyPatch(typeof(ShopDescriptionController))]
    public static class ShopDescriptionControllerPatch
    {
        public static ShopGoods CurrentShopGoods { get; set; }
        public static ItemUIInfo CurrentItemInfo { get; set; }

        [HarmonyPostfix]
        [HarmonyPatch("UpdateParam")]
        public static void UpdateParam(ShopDescriptionController __instance, ShopScrollObject shopSelectObject, ItemUIInfo info)
        {
            // Should not trigger while we are trying to sell
            ShopScrollController scrollController = __instance.GetComponentInParent<ShopScrollController>();
            if (scrollController == null || shopSelectObject == null)
            {
                //MelonLogger.Error("shopSelectObject null");
                return;
            }

            if (scrollController.IsSellMode)
            {
                CurrentItemInfo = info;
                CurrentShopGoods = null;
                return;
            } else
            {
                CurrentItemInfo = null;
            }

            CurrentShopGoods = shopSelectObject.MasterShopGoods;

            if (CurrentShopGoods == null)
            {
                //MelonLogger.Error("MasterShopGoods null");
                return;
            }

            //MelonLogger.Msg($"ShopDescriptionControllerPatch: Updating description for ShopGoods {CurrentShopGoods.mId} with item {CurrentShopGoods.mItem}");
            ArchipelagoLocationID archipelagoLocationID = new GameLocationID(CurrentShopGoods.mId).ToArchipelagoLocation(LocationType.ShopGood);
            if (Core.save.TryGetArchipelagoItem(archipelagoLocationID, out ArchipelagoItem archiItem)) 
            {
                if (ModOptions.shop_hints)
                {
                    //MelonLogger.Msg("Create hint call");
                    archipelagoLocationID.CreateHint();
                }


                //MelonLogger.Msg($"ShopDescriptionControllerPatch: Updating description for Archipelago item {mMasterShopGoods.mId}");
                if (CurrentShopGoods.Item == (AllItems.ELabel)Core.ARCHIPELAGO_ITEM_ID)
                {
                    if (__instance.mValuablesDescription == null)
                    {
                        //MelonLogger.Error("mValuablesDescription null");
                        return;
                    }
                    

                    //MelonLogger.Msg($"ShopDescriptionControllerPatch: Found Archipelago item {archiItem.name} with {info.MasterBadge.ItemName} for ShopGoods {mMasterShopGoods.mId}");
                    __instance.mValuablesDescription.mItemNameText.text = $"{archiItem.name}";
                    __instance.mValuablesDescription.SetFlavorText(archiItem.description);

                    IconReplacement.SetCustomSprite(archiItem, __instance.mValuablesDescription.mItemImage, (image) => SetImage(__instance, image));
                }
            }

            
        }

        public static void SetImage(ShopDescriptionController __instance, Image image)
        {
            if (__instance.mValuablesDescription != null)
            {
                //var image = __instance.mValuablesDescription.mItemImage;
                //image.sprite = sprite;
                __instance.mValuablesDescription.mItemImage = image;
            }
        }
    }

    [HarmonyPatch(typeof(ShopScrollObject))]
    public static class ShopScrollObjectPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch("SetImage")]
        public static void PostSetImage(ItemUIInfo info, ShopScrollObject __instance)
        {
            ShopItemUIInfo shopInfo = info.TryCast<ShopItemUIInfo>();
            if (shopInfo == null) { return; }
            ShopGoods goods = shopInfo.MasterShopGoods;
            if (goods.Item == (AllItems.ELabel)Core.ARCHIPELAGO_ITEM_ID && Core.save.TryGetArchipelagoItem(new GameLocationID(goods.mId).ToArchipelagoLocation(LocationType.ShopGood), out ArchipelagoItem archiItem))
            {
                IconReplacement.SetCustomSprite(archiItem, __instance.mBadgeImage, (image) => SetImage(__instance, image));
            }
        }

        public static void SetImage(ShopScrollObject __instance, Image image)
        {
            if (__instance.mBadgeImage != null)
            {
                //var image = __instance.mBadgeImage;
                //image.sprite = sprite;
                __instance.mBadgeImage = image;
            }
        }
    }

    //----------------------------------------------------------------------------------------------------------------
    //SaveDataBadge RemovlaPrevention Patch
    //---------------------------------------------------------------------------------------------------------------

    [HarmonyPatch(typeof(SaveDataBadge))]
    public static class SaveDataBadgeRemovalPatch
    {
        public static bool noLossMode = false;
        [HarmonyPrefix]
        [HarmonyPatch("RemoveMyBadge")]
        public static bool PreRemoveMyBadge(SaveDataBadge __instance, int index)
        {
            //Set by Exchanges
            if (noLossMode) { return false; }

            //Check if the badge is one needed for exchanges!
            SaveDataBadge.IMyBadge myBadge = __instance.GetMyBadge(index);
            Badge badge = MasterDataBase<Badge>.Get((int)myBadge.Id);
            //MelonLogger.Msg(__instance.mBadgeKindCountList[(int)myBadge.Id]);
            bool leaveAtLeastOneLeft = __instance.mBadgeKindCountList[(int)myBadge.Id] > 1;
            bool gotName = NEOTwewyDataManager.TryGetName((int)badge.ItemId, ItemType.AllItems, out string name);
            bool progressivePin = ModOptions.pin_classification.TryGetValue(name, out int classification);
            if (ExchangeDataManager.TryGetExchangeItemMinimalCount((int)badge.ItemId,out int count))
            { //Do we have more than we will ever need, if yes those can vanish!
                return __instance.mBadgeKindCountList[(int)myBadge.Id] > count && leaveAtLeastOneLeft;
            }
            //MelonLogger.Msg($"Badge {name} with item {badge.ItemId} is  {progressivePin} and we have leaveAtLeastOneLeft {leaveAtLeastOneLeft} => {(!progressivePin || leaveAtLeastOneLeft)}");
            //Non progressive we can lose, otherwise make sure we have at least one!
            return !progressivePin || leaveAtLeastOneLeft;
        }

        [HarmonyPostfix]
        [HarmonyPatch("EvolveMyBadge")]
        public static void PreEvolve(SaveDataBadge __instance, SaveDataBadge.IMyBadge badge, Badge.ELabel newBadge)
        {
            //MelonLogger.Msg($"Evolve {badge.Id} into {newBadge}");
            Badge badgeObject = MasterDataBase<Badge>.Get((int)badge.Id);
            if(__instance.mBadgeKindCountList[(int)badgeObject.Id] == 1)
            {//Always add a new copy if it is the last one so we cannot lose access to any Pins
                __instance.AddMyBadge(badge.Id, isNew: badge.IsNew);
            }
            else if (ExchangeDataManager.TryGetExchangeItemMinimalCount((int)badgeObject.ItemId, out int count))
            {
                if(__instance.mBadgeKindCountList[(int)badgeObject.Id] <= count)
                {
                    __instance.AddMyBadge(badge.Id, isNew: badge.IsNew);
                }
            }
        }
    }

    //----------------------------------------------------------------------------------------------------------------
    //Exchange Data from JSON
    //---------------------------------------------------------------------------------------------------------------

    public static class ExchangeDataManager
    {
        private static string INPUT_PATH = "Mods/NeoTwewyArchipelago/Data/exchange_input.json";
        private static string MULTIPLIER_PATH = "Mods/NeoTwewyArchipelago/Data/exchange_multipliers.json";
        private static string EXCHANGE_PATH = "Mods/NeoTwewyArchipelago/Data/exchange_totals.json";

        private static bool __init = false;

        //List of item ids that follow special removal rules
        private static Dictionary<int, int> EXCHANGE_MATERIAL_IDS = new() { };
        private static Dictionary<int,int> EXCHANGE_MULTIPLIERS = new() { };
        private static Dictionary<int, Dictionary<string,int>> EXCHANGES = new() { };

        public static bool TryGetExchangeItemMinimalCount(int id, out int count)
        {
            return EXCHANGE_MATERIAL_IDS.TryGetValue(id, out count);
        }

        public static int GetExchangeMultiplier(int index)
        {
            if(EXCHANGE_MULTIPLIERS.TryGetValue(index, out var multiplier))
            {
                return multiplier;
            }
            return 1;
        }

        public static int GetExchangeMaterialRequired(int exchangeIndex, int itemId)
        {
            if (EXCHANGES.TryGetValue(exchangeIndex, out Dictionary<string,int> materials))
            {
                foreach(KeyValuePair<string,int> pair in materials)
                {
                    int id = NEOTwewyDataManager.item_data[pair.Key].id;
                    //MelonLogger.Msg($"Compare {itemId} to {pair.Key} {id}");
                    if(id == itemId)
                    {
                        //MelonLogger.Msg($"for {exchangeIndex} {itemId} return {pair.Key} {pair.Value}");
                        return pair.Value;
                    }
                }
                //MelonLogger.Msg($"for {exchangeIndex} {itemId} return -1 cause code not working yet");
                return -1;
            }
            return -1;
        }

        public static void Initialize()
        {
            if (!__init)
            {
                if (File.Exists(INPUT_PATH))
                {
                    string json = File.ReadAllText(INPUT_PATH);
                    try
                    {
                        Dictionary<string, int> materials = JsonConvert.DeserializeObject<Dictionary<string, int>>(json);
                        foreach(KeyValuePair<string, int> pair in materials)
                        {
                            if(pair.Value > 0)
                            {
                                EXCHANGE_MATERIAL_IDS.Add(NEOTwewyDataManager.item_data[pair.Key].id, pair.Value);
                            } 
                        }
                        
                    }
                    catch (Exception e)
                    {
                        MelonLogger.Error(e);
                        MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {INPUT_PATH}, please make sure you installed the mod correctly!");
                        return;
                    }
                }
                else
                {
                    MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {INPUT_PATH}, please make sure you installed the mod correctly!");
                }

                if (File.Exists(MULTIPLIER_PATH))
                {
                    string json = File.ReadAllText(MULTIPLIER_PATH);
                    try
                    {
                        EXCHANGE_MULTIPLIERS = JsonConvert.DeserializeObject<Dictionary<int, int>>(json);
                    }
                    catch (Exception e)
                    {
                        MelonLogger.Error(e);
                        MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {MULTIPLIER_PATH}, please make sure you installed the mod correctly!");
                        return;
                    }
                }
                else
                {
                    MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {MULTIPLIER_PATH}, please make sure you installed the mod correctly!");
                }

                if (File.Exists(EXCHANGE_PATH))
                {
                    string json = File.ReadAllText(EXCHANGE_PATH);
                    try
                    {
                        EXCHANGES = JsonConvert.DeserializeObject<Dictionary<int, Dictionary<string,int>>>(json);
                    }
                    catch (Exception e)
                    {
                        MelonLogger.Error(e);
                        MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {EXCHANGE_PATH}, please make sure you installed the mod correctly!");
                        return;
                    }
                }
                else
                {
                    MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {EXCHANGE_PATH}, please make sure you installed the mod correctly!");
                }

                __init = true;
            }
        }
    }

}
