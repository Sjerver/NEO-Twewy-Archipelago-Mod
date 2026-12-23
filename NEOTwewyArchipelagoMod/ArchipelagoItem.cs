using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;
using Il2Cpp;
using Il2CppMaster;
using Il2CppUI;
using Il2CppUI.Utility;
using MelonLoader;
using Newtonsoft.Json;
using static MelonLoader.MelonLogger;

namespace NEOTwewyArchipelagoMod
{
    public class ArchipelagoItem
    {
        /// <summary>
        /// The id of the item received from archipelago in game
        /// May be the archipelago replacement id as well
        /// </summary>
        public long id { get; set; }
        public string name { get; set; }
        public ArchipelagoLocationID locationID { get; set; }
        public string locationName { get; set; }
        /// <summary>
        /// The id of the item in the archipelago system
        /// </summary>
        public long archipelagoID { get; set; }
        public string itemGame { get; set; }
        /// <summary>
        /// How many of the actual item this item represents
        /// Example: 5 FP is only 1 item in the archipelago world
        /// </summary>
        public long count { get; set; }
        /// <summary>
        /// The player the item is for
        /// </summary>
        public string player { get; set; }

        public ItemType itemType { get; set; }

        public ItemFlags flags { get; set; }
        public int location_playerID { get; set; }

        public string description { get; set; }

        [JsonConstructor]
        public ArchipelagoItem(long id, string name, ArchipelagoLocationID locationID, string locationName, long archipelagoID, string itemGame, long count, string player, ItemType type, ItemFlags flags, int location_playerID)
        {
            this.id = id;
            this.name = name;
            this.locationID = locationID;
            this.locationName = locationName;
            this.archipelagoID = archipelagoID;
            this.itemGame = itemGame;
            this.count = count;
            this.player = player;
            this.itemType = type;
            this.flags = flags;
            this.location_playerID = location_playerID;


            InitializeDescription();
        }

        public ArchipelagoItem(long id, ScoutedItemInfo info)
        {
            long itemCount = 1;
            ItemType itemType = ItemType.OtherGame;
            if (info.ItemGame == Core.GAME_NAME && info.Player.Name == Config.Data.slotName)
            {
                itemCount = NEOTwewyDataManager.item_data[info.ItemName].count;
                itemType = NEOTwewyDataManager.item_data[info.ItemName].type;
            }

            this.id = id;
            name = info.ItemName;
            locationID = new ArchipelagoLocationID(info.LocationId);
            locationName = info.LocationName;
            archipelagoID = info.ItemId;
            itemGame = info.ItemGame;
            count = itemCount;
            player = info.Player.Name;
            this.itemType = itemType;
            flags = info.Flags;
            location_playerID = Core.client.Slot;


            InitializeDescription();
        }
        /* The difference between ItemInfo and ScoutedItemInfo is:
         * ItemInfo: Player is the one the item is LOCATED IN
         * ScoutedItemInfo: Player is the one the item is FOR
         */
        public ArchipelagoItem(PendingItem pendingItem)
        {
            ItemInfo info = pendingItem.Item;
            long id = ArchipelagoData.ReceivableRewards[pendingItem.Item.ItemId].id;

            long itemCount = 1;
            ItemType itemType = ItemType.OtherGame;
            //Pending items are always for our game
            itemCount = NEOTwewyDataManager.item_data[info.ItemName].count;
            itemType = NEOTwewyDataManager.item_data[info.ItemName].type;


            this.id = id;
            name = info.ItemName;
            locationID = new ArchipelagoLocationID(info.LocationId);
            locationName = info.LocationName;
            archipelagoID = info.ItemId;
            itemGame = info.ItemGame;
            count = itemCount;
            player = Config.Data.slotName; //Item always for us
            this.itemType = itemType;
            flags = info.Flags;
            location_playerID = info.Player.Slot;


            InitializeDescription();
        }

        public override string ToString()
        {
            return $"{id}/{archipelagoID}: {name} Ct:{count} [{locationID} {locationName}] [{itemGame} {player}] {itemType}";
        }

        public bool IsOurLocation()
        {
            return player == Config.Data.slotName && Core.save.TryGetArchipelagoItem(locationID, out ArchipelagoItem _);
        }

        public bool IsItemFromOurSlot()
        {
            return itemGame == Core.GAME_NAME && player == Config.Data.slotName;
        }

        public bool IsProgression()
        {
            return (flags & ItemFlags.Advancement) == ItemFlags.Advancement;
        }

        public HintStatus GetHintStatus()
        {
            if((flags & ItemFlags.Advancement) == ItemFlags.Advancement)
            {
                return HintStatus.Priority;
            } else if((flags & ItemFlags.Trap) == ItemFlags.Trap)
            {
                return HintStatus.Avoid;
            }
            else if ((flags & ItemFlags.NeverExclude) == ItemFlags.NeverExclude)
            {
                return HintStatus.Priority;
            }
            else if ((flags & ItemFlags.None) == ItemFlags.None)
            {
                return HintStatus.NoPriority;
            }
            return HintStatus.Unspecified;
        }

        private void InitializeDescription()
        {
            description = $"A pin reminiscent of {player}'s {itemGame}.";

            if (IsProgression())
            {
                description += "\nIt seems important.";
            }

            //Non Archipelago Item Handling!
            if (itemType == ItemType.AllItems && id != NEOTwewyDataManager.DIVE_FP_ID)
            {
                AllItems allItem = MasterDataBase<AllItems>.Get((int)id);
                description = TextManager.GetText(allItem.Info);
                if(allItem.ItemType == ItemConst.EItemType.Book)
                {
                    Book book = UIUtility.GetBook(allItem);
                    if(!book.IsSecretReport() && book.mText.Length > 0)
                    {
                        description = TextManager.GetText(book.mText[0]);
                    }
                }

            }
            else if (itemType == ItemType.AllItems && id == NEOTwewyDataManager.DIVE_FP_ID)
            {
                description = $"Friendship points can be used to unlock skills in the Social Network.";
            }
            else if (itemType == ItemType.SocialNode)
            {
                description = $"Unlocks their respective node in the Social Network.";
            }
            else if (itemType == ItemType.VIP)
            {
                description = $"Increases VIP level for this brand by 1.";
            }
            else if (itemType == ItemType.Skill)
            {
                Skill skill = MasterDataBase<Skill>.Get((int)id);
                description = $"{TextManager.GetText(skill.Info)}";
                //MelonLogger.Msg($"Skill description{description}\n{skill.Name}");
                if (description.Contains("PF_SKL_Info"))
                {//Replace with PC text!
                    description = description.Split("<")[1].Split(">")[0];
                    description = TextManager.GetText("PF_PC_" + description.Split("PF_")[1]);;
                }
            }
            else if (itemType == ItemType.Keyword)
            {
                description = $"A keyword used for imprinting.";
            } else if (itemType == ItemType.PlayerCharacter)
            {
                description = $"{name} joins your Party!";
            }
        }

        public bool WorksNaturallyInShop()
        {
            List<long> NON_SHOP_ITEMS = new List<long> {
                30000, //FP_ITEM_ID
            };
            return !(NON_SHOP_ITEMS.Contains(id) || count > 1 || itemType != ItemType.AllItems);
        }

        public bool WorksNaturallyInShopExchange()
        {
            bool worksInShop = WorksNaturallyInShop();
            bool exchangeCondition = false;
            if (itemType == ItemType.AllItems)
            {
                AllItems allItems = MasterDataBase<AllItems>.Get((int)id);
                if(allItems.ItemType == ItemConst.EItemType.Badge || allItems.ItemType == ItemConst.EItemType.Costume)
                {
                    exchangeCondition = true;
                }
            }
            return worksInShop && exchangeCondition;
        }
    }


    public class QueuedReward : ArchipelagoItem
    {//This class is used for rewards received from the server

        public long ItemIndex { get; set; }

        [JsonConstructor]
        public QueuedReward(long index, long id, string name, ArchipelagoLocationID locationID, string locationName, long archipelagoID, string itemGame, long count, string player, ItemType type, ItemFlags flags, int location_playerID) :
            base(id, name, locationID, locationName, archipelagoID, itemGame, count, player, type, flags, location_playerID)
        {
            ItemIndex = index;
        }

        public QueuedReward(int itemId, ItemType type = ItemType.AllItems) :
            base(itemId, "INVALID ITEM", new ArchipelagoLocationID(-1), "INVALID LOCATION", itemId, "NO GAME", 1, "NO PLAYER", type, ItemFlags.None, Core.client.Slot)
        {//Used for debug item giving
            ItemIndex = -1000;
        }

        public QueuedReward(PendingItem pendingItem) :
            base(pendingItem)
        {
            ItemIndex = pendingItem.Index;
        }

        public int RewardID()
        {
            //MelonLogger.Msg(this);
            return ArchipelagoData.ReceivableRewards[archipelagoID].reward_ID;
        }

        public int GameID()
        {
            return (int)this.id;
        }
    }

    public class HintOnlyItem : ArchipelagoItem
    {
        [JsonConstructor]
        public HintOnlyItem(long itemId, long locationID, int location_playerID) :
            base(itemId, "INVALID ITEM", new ArchipelagoLocationID(locationID), "INVALID LOCATION", itemId, "NO GAME", 1, "NO PLAYER", ItemType.OtherGame, ItemFlags.Advancement, location_playerID)
        {
        }
    }
}
