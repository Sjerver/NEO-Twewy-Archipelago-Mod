using Archipelago.MultiClient.Net.Helpers;
using HarmonyLib;
using Il2Cpp;
using Il2CppMaster;
using Il2CppScenario;
using Il2CppUI.ReaperSns;
using Il2CppUI.Sns;
using MelonLoader;
using Newtonsoft.Json;
using static MelonLoader.MelonLogger;

namespace NEOTwewyArchipelagoMod.HarmonyPatches
{
    [HarmonyPatch(typeof(FieldManager))]
    public static class PatchFieldManagerImprint
    {
        private static ArchipelagoItem currentKeyword = null;

        public static void CustomReserveImprintKeyword(ArchipelagoItem item)
        {
            //MelonLogger.Msg($"Attempt custom keyword flow for {item.name}");
            currentKeyword = item;
            FieldManager.Instance.GetReserveImprintKeyword((ImprintKeyword.ELabel)item.id);
        }
        
        [HarmonyPatch("GetReserveImprintKeyword")]
        [HarmonyPrefix]
        public static bool PreGetReserveImprintKeyword(ImprintKeyword.ELabel inImprintKeyword, bool __result)
        {
            if (currentKeyword != null)
            {//For custom item workflow
             //Temporarily set to "not gotten" to make GetReserveImprintKeyword act "normally" and then gets set to true "normally"
                SaveDataSns saveData = SaveLoadController.Get<SaveDataSns>();
                saveData.SetImprintKeyword(inImprintKeyword, false);
                currentKeyword = null;
                return true;
            }

            //Archipelago Logic
            ImprintKeyword keyword = MasterDataBase<ImprintKeyword>.Get((int)inImprintKeyword);
            //MelonLogger.Msg($"Reserve Prevent {TextManager.GetText(keyword.mKeyword)}");

            GameLocationID gameLocationID = new GameLocationID((int)inImprintKeyword);
            ArchipelagoLocationID archipelagoLocationID = gameLocationID.ToArchipelagoLocation(LocationType.ImprintKeyword);
            //MelonLogger.Msg($"archipelagoLocationID {archipelagoLocationID}");
            if (!archipelagoLocationID.TryGetItem(out ArchipelagoItem item)) { return true; }
            Core.save.enqueueLocation(archipelagoLocationID);

            __result = false;
            return false;
        }
    }

    [HarmonyPatch(typeof(ScenarioIndexKindExtensions))]
    public static class EvaluateImprintKeyword
    //Both of these always trigger even if Node is already met / relationship established, which is what we need
    {
        [HarmonyPrefix]
        [HarmonyPatch("Evaluate")]
        public static bool Evaluate(int self, int index, ref bool __result)
        {
            if ((int)ScenarioIndexKind.ImprintKeyword == self)
            {
                ImprintKeyword keyword = MasterDataBase<ImprintKeyword>.Get(index);
                GameLocationID gameLocationID = new GameLocationID(index);
                ArchipelagoLocationID archipelagoLocationID = gameLocationID.ToArchipelagoLocation(LocationType.ImprintKeyword);
                if (!archipelagoLocationID.TryGetItem(out ArchipelagoItem item)) { return true; }

                if (Core.save.IsLocationChecked(archipelagoLocationID))
                {
                    __result = false;
                    return false;
                }
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(ReaperSnsUI))]
    public static class PatchReaperSnsUI
    {
        [HarmonyPatch("SequenceImprintGetIn")]
        [HarmonyPrefix]
        public static bool PreSequenceImprintGetIn(ReaperSnsUI __instance)
        {
            ImprintKeyword keyword = MasterDataBase<ImprintKeyword>.Get((int)__instance.mGetKeywordID);
            //MelonLogger.Msg($"Seqeunce Prevent {TextManager.GetText(keyword.mKeyword)}");

            GameLocationID gameLocationID = new GameLocationID((int)__instance.mGetKeywordID);
            ArchipelagoLocationID archipelagoLocationID = gameLocationID.ToArchipelagoLocation(LocationType.ImprintKeyword);
            if (!archipelagoLocationID.TryGetItem(out ArchipelagoItem item)) { return true; }
            Core.save.enqueueLocation(archipelagoLocationID);


            __instance.mReaperSnsSelectController.IsActive = true;
            __instance.mReaperSnsSelectController.IsEnableCansel = true;
            __instance.mReaperSnsSelectController.IsSelectActive = true;

            __instance.mUIGuide.SetButtonAllGrayOut(false);

            __instance.Sequence.ChangeState(new Action(__instance.SequenceImprintGetWait));
            return false;
        }

        //----------------------------------------------------------------------------------------------------------------
        //SequenceIn Fix to trigger it even though Item is already gotten
        //----------------------------------------------------------------------------------------------------------------

        public static ImprintKeyword.ELabel tempLabel = ImprintKeyword.ELabel.Invalid;
        public static bool keyWordState = false;

        private static void FakeKeywordState(ImprintKeyword.ELabel keywordLabel)
        {
            SaveDataSns saveData = SaveLoadController.Get<SaveDataSns>();
            keyWordState = saveData.GetIsImprintKeyword(keywordLabel);
            if (keyWordState)
            { //If we already have keyword temporarily disable it
                tempLabel = keywordLabel;
                saveData.SetImprintKeyword(keywordLabel, false);
            }
        }

        private static void RestoreKeywordState()
        {
            if (tempLabel != ImprintKeyword.ELabel.Invalid)
            {
                SaveDataSns saveData = SaveLoadController.Get<SaveDataSns>();
                saveData.SetImprintKeyword(tempLabel, keyWordState);
                tempLabel = ImprintKeyword.ELabel.Invalid;
                keyWordState = false;
            }
        }

        [HarmonyPatch("SequenceIn")]
        [HarmonyPrefix]
        public static void PreSequenceIn(ReaperSnsUI __instance)
        {
            ImprintKeyword.ELabel keywordLabel = __instance.GetImprintKeyword(__instance.mReaperSnsSelectController.GetScrollDataTop());
            if (keywordLabel == ImprintKeyword.ELabel.Invalid) { return; }
            ImprintKeyword keyword = MasterDataBase<ImprintKeyword>.Get((int)keywordLabel);

            GameLocationID gameLocationID = new GameLocationID((int)keywordLabel);
            ArchipelagoLocationID archipelagoLocationID = gameLocationID.ToArchipelagoLocation(LocationType.ImprintKeyword);
            //MelonLogger.Msg($"SeqeunceIn for {TextManager.GetText(keyword.mKeyword)} {archipelagoLocationID}");
            if (!archipelagoLocationID.TryGetItem(out ArchipelagoItem item)) { return; }
            FakeKeywordState(keywordLabel);
        }

        [HarmonyPatch("SequenceIn")]
        [HarmonyPostfix]
        public static void PostSequenceIn(ReaperSnsUI __instance)
        {
            RestoreKeywordState();
        }

        //----------------------------------------------------------------------------------------------------------------
        //OnEndClearEventCallBack Fix to trigger it even though Item is already gotten
        //----------------------------------------------------------------------------------------------------------------

        [HarmonyPatch("OnEndClearEventCallBack")]
        [HarmonyPrefix]
        public static void PreOnEndClearEventCallBack(ReaperSnsUI __instance)
        {
            ImprintKeyword.ELabel keywordLabel = __instance.mReaperSnsSelectController.SnsParam.GetKeyword(__instance.mReaperSnsSelectController.GetSelectData());
            if (keywordLabel == ImprintKeyword.ELabel.Invalid) { return; }
            ImprintKeyword keyword = MasterDataBase<ImprintKeyword>.Get((int)keywordLabel);

            GameLocationID gameLocationID = new GameLocationID((int)keywordLabel);
            ArchipelagoLocationID archipelagoLocationID = gameLocationID.ToArchipelagoLocation(LocationType.ImprintKeyword);
            
            if (!archipelagoLocationID.TryGetItem(out ArchipelagoItem item)) { return; }
            FakeKeywordState(keywordLabel);
        }

        [HarmonyPatch("OnEndClearEventCallBack")]
        [HarmonyPostfix]
        public static void PostOnEndClearEventCallBack(ReaperSnsUI __instance)
        {
            RestoreKeywordState();
        }

        //----------------------------------------------------------------------------------------------------------------
        //OnMatchingSelectChanged Fix to trigger it even though Item is already gotten
        //----------------------------------------------------------------------------------------------------------------

        [HarmonyPatch("OnMatchingSelectChanged")]
        [HarmonyPrefix]
        public static void PreOnMatchingSelectChanged(ReaperSnsUI __instance)
        {
            ImprintKeyword.ELabel keywordLabel = __instance.mReaperSnsSelectController.SnsParam.GetKeyword(__instance.mReaperSnsSelectController.GetSelectData());
            if (keywordLabel == ImprintKeyword.ELabel.Invalid) { return; }
            ImprintKeyword keyword = MasterDataBase<ImprintKeyword>.Get((int)keywordLabel);

            GameLocationID gameLocationID = new GameLocationID((int)keywordLabel);
            ArchipelagoLocationID archipelagoLocationID = gameLocationID.ToArchipelagoLocation(LocationType.ImprintKeyword);
            
            if (!archipelagoLocationID.TryGetItem(out ArchipelagoItem item)) { return; }
            FakeKeywordState(keywordLabel);
        }

        [HarmonyPatch("OnMatchingSelectChanged")]
        [HarmonyPostfix]
        public static void PostOnMatchingSelectChanged(ReaperSnsUI __instance)
        {
            RestoreKeywordState();
        }

    }

    [HarmonyPatch(typeof(SnsDataAccessor.SnsParam))]
    public static class PatchSnsParam
    {
        [HarmonyPatch("GetTextImportant")]
        [HarmonyPostfix]
        public static void PostGetTextImportant(SnsDataAccessor.SnsParam __instance, ref SnsDataAccessor.SnsParam.ETextImportant __result)
        { //TODO: Test if this works. Did not seem like it?
            int allKeywords = 0;
            int readKeywords = 0;
            foreach(uint index in __instance.Data)
            {
                ImprintKeyword.ELabel keywordLabel = __instance.GetKeyword((int)index);
                if (keywordLabel == ImprintKeyword.ELabel.Invalid) { continue; }
                //MelonLogger.Msg($"Keyword for {__instance.mSnsID}: {keywordLabel}");
                allKeywords++;
                GameLocationID gameLocationID = new GameLocationID((int)keywordLabel);
                ArchipelagoLocationID archipelagoLocationID = gameLocationID.ToArchipelagoLocation(LocationType.ImprintKeyword);

                if (!archipelagoLocationID.TryGetItem(out ArchipelagoItem item)) { continue; }
                if (Core.save.IsLocationChecked(archipelagoLocationID))
                {
                    readKeywords++;
                }
            }
            
            if (allKeywords > 0 && allKeywords > readKeywords)
            {
                __result = SnsDataAccessor.SnsParam.ETextImportant.Important;
                //MelonLogger.Msg($"Result post-change for {__instance.mSnsID}: {__result} => Important");
            } else if (allKeywords > 0 && allKeywords == readKeywords)
            {
                __result = SnsDataAccessor.SnsParam.ETextImportant.Reading;
                //MelonLogger.Msg($"Result post-change for {__instance.mSnsID}: {__result} => Reading");
            }
            
        }
    }

    /**
     * SaveDataSns$$SetImprintKeyword called by
     * UI.ReaperSns.ReaperSnsUI$$SequenceImprintGetIn
       FieldManager$$GetReserveImprintKeyword               
     * 
     * SaveDataSns$$GetImprintKeyword called by
     * FieldManager$$GetReserveImprintKeyword               -> Reworked for Locations!
        UI.ReaperSns.ReaperSnsUI$$CreateUIImprint           -> Item!
        UI.ReaperSns.ReaperSnsUI$$OnEndClearEventCallBack   -> Reworked for Locations!
        UI.ReaperSns.ReaperSnsUI$$OnMatchingSelectChanged   -> Reworked for Locations!
        UI.ReaperSns.ReaperSnsUI$$SequenceIn                -> Reworked for Locations!
        UI.Sns.SnsDataAccessor.SnsParam$$GetTextImportant   -> Rework for location
        Scenario.ScenarioIndexKindExtensions$$Evaluate      -> Reworked for Locations!
     **/

    public static class ImprintDataManager
    {
        private static string IMPRINT_PATH = "Mods/NeoTwewyArchipelago/Data/imprint_locations.json";

        private static bool __imprintInit = false;

        //Keyword id -> Archi location id
        private static Dictionary<long, long> IMPRINT_MAP = new() { };

        public static bool TryGetImprintLocationId(ImprintKeyword.ELabel label,out long id)
        {
            return IMPRINT_MAP.TryGetValue((int)label, out id);
        }

        public static bool TryGetImprintLocationId(long label, out long id)
        {
            return IMPRINT_MAP.TryGetValue((int)label, out id);
        }

        public static void Initialize()
        {
            if (!__imprintInit)
            {
                if (File.Exists(IMPRINT_PATH))
                {
                    string json = File.ReadAllText(IMPRINT_PATH);
                    try
                    {
                        IMPRINT_MAP = JsonConvert.DeserializeObject<Dictionary<long, long>>(json);
                    }
                    catch (Exception e)
                    {
                        MelonLogger.Error(e);
                        MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {IMPRINT_PATH}, please make sure you installed the mod correctly!");
                        return;
                    }
                }
                else
                {
                    MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {IMPRINT_PATH}, please make sure you installed the mod correctly!");
                }

                __imprintInit = true;
            }
        }
    }
}

