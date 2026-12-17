using Il2Cpp;
using Il2CppMaster;
using Il2CppSteamworks;
using Il2CppUI.Utility;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine.UI;
using static Il2Cpp.SortWindow;
using static Il2CppCustomComponents.LinedRectGraphic.LinedRect;
using static MelonLoader.MelonLogger;

namespace NEOTwewyArchipelagoMod
{
    public static class RuleInterpreter
    {
        public static bool CanReachRegion(string regionName)
        {
            if (Regex.IsMatch(regionName, "W[1-4]D[1-7]??\\z"))
            {
                int day = ((int)regionName[1] - 1) * 7 + (int)regionName[3] + regionName.Split("'").Length;
                return day < SaveLoadController.Get<SaveDataField>().GetNewestDateDay();

            }
            else
            {
                MelonLogger.Error($"CanReachRegion: {regionName} region name cannot parse");
                return false;
            }
        }

        public static bool Has(ArchipelagoItem item, int count = 1)
        {
            return Has(item.name, count);
        }

        public static bool Has(string itemName, int count = 1)
        {
            if(NEOTwewyDataManager.item_data.TryGetValue(itemName, out NEOTwewyItemData data))
            {
                long itemID = data.id;
                ItemType itemType = data.type;
                switch (itemType)
                {
                    case ItemType.Keyword:
                        SaveDataSns saveDataSns = SaveLoadController.Get<SaveDataSns>();
                        if (saveDataSns.GetIsImprintKeyword((Il2CppMaster.ImprintKeyword.ELabel)itemID))
                        {
                            return true;
                        }
                        break;

                    case ItemType.AllItems:
                        SaveDataRecord saveDataRecord = SaveLoadController.Get<SaveDataRecord>();
                        if (saveDataRecord.IsGetItem((AllItems.ELabel)itemID))
                        {
                            AllItems allItem = MasterDataBase<AllItems>.Get((int)itemID);

                            if(allItem.ItemType == ItemConst.EItemType.Badge)
                            {
                                SaveDataBadge saveDataBadge = SaveLoadController.Get<SaveDataBadge>();
                                Badge badge = UIUtility.GetBadge(allItem);
                                return saveDataBadge.mBadgeKindCountList[(int)badge.Id] >= count;
                            } else if (count > 1)
                            {
                                MelonLogger.Error($"Count < 1 not implemented for {itemType} {allItem.ItemType}");
                                return false;
                            }

                            return true;
                        }
                        break;

                    default:
                        MelonLogger.Msg($"No save data check for {itemType} yet");
                        break;
                }
            } else
            {
                MelonLogger.Error($"Has: {itemName} itemName not found");
            }
               
            return false;
        }
    }

}
