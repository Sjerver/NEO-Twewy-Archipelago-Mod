using Harmony;
using Il2Cpp;
using Il2CppMaster;
using Il2CppSteamworks;
using MelonLoader;
using NEOTwewyArchipelagoMod;
using NEOTwewyArchipelagoMod.HarmonyPatches;
using Newtonsoft;
using Newtonsoft.Json;
using System.ComponentModel;
using UnityEngine.XR;
using static Il2Cpp.SaveDataDive;

namespace NEOTwewyArchipelagoMod
{
    public class ArchipelagoData
    {
        //The starting ID for the inserted rewards so we can receive items from archipelago, and the current ID we are at
        public static long ARCHI_RECEIVE_START = 9_000_000;
        private static long archiReceiveID = 9_000_000;

        public static bool DataLoaded { get; set; } = false;

        //ArchipelagoItemID, RewardID
        public static Dictionary<long, NEOTwewyItemData> ReceivableRewards = new();

        public static long DLC_LOCATION_MODIFIER = 1_900_000;
        public static long SCENARIO_LOCATION_MODIFIER   = 1_000_000;
        public static long PLAYER_LOCATION_MODIFIER = 801_000;
        public static long STRUGGLE_LOCATION_MODIFIER = 800_000;
        public static long IMPRINT_KEYWORD_LOCATION_MODIFIER = 700_000;
        public static long SKILL_LOCATION_MODIFIER      = 600_000;
        public static long SOCIAL_NODE_LOCATION_MODIFIER = 500_000;
        public static long PIG_DROP_MODIFIER            = 410_000;
        public static long NOISE_DROP_MODIFIER          = 400_000;
        public static long DIVE_LOCATION_MODIFIER       = 300_000;
        public static long VIP_LOCATION_MODIFIER        = 210_000;
        public static long SHOP_LOCATION_MODIFIER       = 200_000;
        

        public static Dictionary<SaveDataDive.EPrizeStatus, long> DIVE_RANK_MODIFIER = new()
        {
            { SaveDataDive.EPrizeStatus.Gold, 0 },
            { SaveDataDive.EPrizeStatus.Silver, 10 },
            { SaveDataDive.EPrizeStatus.Bronze, 20 },
        };

        public static LocationType GetLocationType(ArchipelagoLocationID aId)
        {
            long id = aId.Value;
            if(id >= ARCHI_RECEIVE_START)
            {
                return LocationType.ArchipelagoReceive;
            }
            else if (id >= DLC_LOCATION_MODIFIER)
            {
                return LocationType.DLC;
            }
            else if (id >= SCENARIO_LOCATION_MODIFIER)
            {
                return LocationType.ScenarioReward;
            }
            else if (id >= PLAYER_LOCATION_MODIFIER)
            {
                return LocationType.PlayerCharacter;
            }
            else if(id >= STRUGGLE_LOCATION_MODIFIER)
            {
                return LocationType.Struggle;
            }
            else if (id >= IMPRINT_KEYWORD_LOCATION_MODIFIER)
            {
                return LocationType.ImprintKeyword;
            }
            else if (id >= SKILL_LOCATION_MODIFIER)
            {
                return LocationType.Skill;
            }
            else if (id >= SOCIAL_NODE_LOCATION_MODIFIER)
            {
                return LocationType.SocialNode;
            }
            else if (id >= PIG_DROP_MODIFIER)
            {
                return LocationType.PigDrop;
            }
            else if (id >= NOISE_DROP_MODIFIER)
            {
                return LocationType.NoiseDrop;
            }
            else if (id >= DIVE_LOCATION_MODIFIER)
            {
                return LocationType.DiveReward;
            }
            else if (id >= VIP_LOCATION_MODIFIER)
            {
                return LocationType.VIP;
            }
            else if (id >= SHOP_LOCATION_MODIFIER)
            {
                return LocationType.ShopGood;
            }
            else
            {
                return LocationType.Vanilla;
            }
        }

        /// <summary>
        /// Returns the vanilla game id of an location from archipelago
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static GameLocationID GetGameLocation(ArchipelagoLocationID id)
        {
            long gameID = id.Value;
            LocationType type = GetLocationType(id);
            switch (type)
            {
                case LocationType.ArchipelagoReceive:
                    break; //These are the same!
                case LocationType.DLC:
                    gameID = gameID - DLC_LOCATION_MODIFIER;
                    break;
                case LocationType.ScenarioReward:
                    gameID = gameID - SCENARIO_LOCATION_MODIFIER;
                    break;
                case LocationType.ImprintKeyword:
                    //No game id to get
                    break;
                case LocationType.PlayerCharacter:
                    gameID = gameID - PLAYER_LOCATION_MODIFIER;
                    break;
                case LocationType.Struggle:
                    gameID = gameID - STRUGGLE_LOCATION_MODIFIER;
                    break;
                case LocationType.Skill:
                    gameID = gameID - SKILL_LOCATION_MODIFIER;
                    break;
                case LocationType.SocialNode:
                    gameID = gameID - SOCIAL_NODE_LOCATION_MODIFIER;
                    break;
                case LocationType.ShopGood:
                    gameID = gameID - SHOP_LOCATION_MODIFIER;
                    break;
                case LocationType.VIP:
                    gameID = gameID - VIP_LOCATION_MODIFIER;
                    break;
                case LocationType.DiveReward:
                    gameID = gameID - DIVE_LOCATION_MODIFIER;
                    break;
                case LocationType.NoiseDrop:
                    gameID = gameID - NOISE_DROP_MODIFIER;
                    break;
                case LocationType.PigDrop:
                    //gameID = gameID - PIG_DROP_MODIFIER;
                    if (PigLocator.TryGetPigDataId(id, out GameLocationID newGameID)) return newGameID;
                    throw new KeyNotFoundException( $"No game location mapping found for pig location {id.Value}");
                default:
                    break;
            }
            return new GameLocationID(gameID);
        }

        /// <summary>
        /// Returns the archipelago location id from a vanilla location id.
        /// </summary>
        /// <param name="rawID"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static ArchipelagoLocationID GetArchipelagoLocation(GameLocationID rawID, LocationType type)
        {
            long archiID = rawID.Value;
            switch (type)
            {
                case LocationType.ArchipelagoReceive:
                    break; //These are the same!
                case LocationType.DLC:
                    archiID = archiID + DLC_LOCATION_MODIFIER;
                    break;
                case LocationType.ScenarioReward:
                    archiID = archiID + SCENARIO_LOCATION_MODIFIER;
                    break;
                case LocationType.PlayerCharacter:
                    archiID = archiID + PLAYER_LOCATION_MODIFIER;
                    break;
                case LocationType.Struggle:
                    archiID = archiID + STRUGGLE_LOCATION_MODIFIER;
                    break;
                case LocationType.ImprintKeyword:
                    if (ImprintDataManager.TryGetImprintLocationId(archiID, out archiID)) { } else
                    {
                        throw new KeyNotFoundException($"No game location mapping found for ImprintKeyword location {rawID.Value}");
                    }                  
                    break;
                case LocationType.Skill:
                    archiID += SKILL_LOCATION_MODIFIER;
                    break;
                case LocationType.SocialNode:
                    archiID += SOCIAL_NODE_LOCATION_MODIFIER;
                    break;
                case LocationType.ShopGood:
                    archiID = archiID + SHOP_LOCATION_MODIFIER;
                    break;
                case LocationType.VIP:
                    archiID = archiID + VIP_LOCATION_MODIFIER;
                    break;
                case LocationType.DiveReward:
                    archiID = archiID + DIVE_LOCATION_MODIFIER;
                    break;
                case LocationType.NoiseDrop:
                    archiID = archiID + NOISE_DROP_MODIFIER;
                    break;
                case LocationType.PigDrop:
                    //archiID = archiID - PIG_DROP_MODIFIER;
                    if (PigLocator.TryGetArchiId(rawID, out ArchipelagoLocationID newArchiID)) return newArchiID;
                    throw new KeyNotFoundException($"No game location mapping found for pig location {rawID.Value}");
                default:
                    break;
            }
            return new ArchipelagoLocationID(archiID);
        }



        public static void AssembleNewRewards()
        {

            foreach (KeyValuePair<string, NEOTwewyItemData> entry in NEOTwewyDataManager.item_data)
            {//Assemble a dictionary for all items we should be able to receive from archipelago
                entry.Value.reward_ID = (int)archiReceiveID;
                ReceivableRewards.Add(entry.Value.arch_id, entry.Value);
                archiReceiveID++;
            }

        }
    }

    public enum ItemType
    {
        OtherGame,
        AllItems,
        Skill,
        SocialNode,
        VIP,
        Keyword,
        PlayerCharacter
    }

    public enum LocationType
    {
        Vanilla,
        ArchipelagoReceive,
        ScenarioReward,
        ShopGood,
        DiveReward,
        NoiseDrop,
        Skill,
        PigDrop,
        DLC,
        SocialNode,
        VIP,
        ImprintKeyword,
        Struggle,
        PlayerCharacter
    }

    [TypeConverter(typeof(GameLocationIDTypeConverter))]
    [JsonConverter(typeof(GameLocationIDConverter))]
    public readonly record struct GameLocationID(long Value){

        public ArchipelagoLocationID ToArchipelagoLocation(LocationType type) => ArchipelagoData.GetArchipelagoLocation(this, type);
    }

    [TypeConverter(typeof(ArchipelagoLocationIDTypeConverter))]
    [JsonConverter(typeof(ArchipelagoLocationIDConverter))]
    public readonly record struct ArchipelagoLocationID(long Value){
        public GameLocationID ToGameLocation() => ArchipelagoData.GetGameLocation(this);

        public LocationType GetLocationType() => ArchipelagoData.GetLocationType(this);

        public bool TryGetItem(out ArchipelagoItem item)
        {
            return Core.save.TryGetArchipelagoItem(this, out item);
        }

        public void CreateHint()
        {
            if(Core.save.TryGetArchipelagoItem(this, out ArchipelagoItem item))
            {
                Core.hintQueue.Enqueue(item);
            }
        }
    }
}
