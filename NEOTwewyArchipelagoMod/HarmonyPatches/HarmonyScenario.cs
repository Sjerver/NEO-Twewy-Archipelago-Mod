using HarmonyLib;
using Il2Cpp;
using Il2CppCriAtomDebugDetail;
using Il2CppMaster;
using Il2CppScenario;
using Il2CppSystem;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEOTwewyArchipelagoMod.HarmonyPatches
{
    [HarmonyPatch(typeof(ScenarioIndexKindExtensions))]
    public static class ScenarioIndexKindExtensionsPatch
    {
        //[HarmonyPrefix]
        //[HarmonyPatch("Evaluate")]
        //public static void Evaluate(int self, int index, ref bool __result)
        //{
        //    ScenarioIndexKind kind = (ScenarioIndexKind)self;
        //    switch (kind)
        //    {
        //        case ScenarioIndexKind.EventFlag:
        //            MelonLogger.Msg($"Evaluate EventFlag {(Event.ELabel)index}");
        //            break;
        //        case ScenarioIndexKind.ScenarioFlag:
        //        case ScenarioIndexKind.SystemFlag:
        //            if (Core.questReadyFlags.Values.Contains((Scenario.EName)index))
        //            {
        //                MelonLogger.Msg($"Evaluate ScenarioFlag {(Scenario.EName)index}");
        //            }
        //            break;
        //        default:
        //            break;
        //    }
        //}

        //[HarmonyPostfix]
        //[HarmonyPatch("Evaluate")]
        //public static void PostEvaluate(int self, int index, ref bool __result)
        //{
        //    ScenarioIndexKind kind = (ScenarioIndexKind)self;
        //    switch (kind)
        //    {
        //        case ScenarioIndexKind.EventFlag:
        //            MelonLogger.Msg($"Evaluate EventFlag {(Event.ELabel)index} => {__result}");
        //            break;
        //        case ScenarioIndexKind.ScenarioFlag:
        //            if (Core.questReadyFlags.Values.Contains((Scenario.EName)index))
        //            {
        //                MelonLogger.Msg($"Evaluate ScenarioFlag {(Scenario.EName)index} => {__result}");
        //            }
        //            break;
        //        default:
        //            break;
        //    }
        //}

        //[HarmonyPrefix]
        //[HarmonyPatch("Accept")]
        //public static void Accept(int self, int index, bool evaluation)
        //{
        //    ScenarioIndexKind kind = (ScenarioIndexKind)self;
        //    switch (kind)
        //    {
        //        case ScenarioIndexKind.EventFlag:
        //            MelonLogger.Msg($"Accept EventFlag {(Event.ELabel)index} => {evaluation}");
        //            break;
        //        case ScenarioIndexKind.ScenarioFlag:
        //        case ScenarioIndexKind.SystemFlag:
        //            if (Core.questReadyFlags.Values.Contains((Scenario.EName)index))
        //            {
        //                MelonLogger.Msg($"Accept ScenarioFlag {(Scenario.EName)index} => {evaluation}");
        //            }
        //            break;
        //        default:
        //            break;
        //    }
        //}

        //[HarmonyPrefix]
        //[HarmonyPatch("Accept_ScenarioFlag")]
        //public static void Accept_ScenarioFlag(int index, bool evaluation)
        //{
        //    MelonLogger.Msg($"Accept_ScenarioFlag ScenarioFlag {(Event.ELabel)index} => {evaluation}");
        //}

        //[HarmonyPrefix]
        //[HarmonyPatch("Accept_SystemFlag")]
        //public static void Accept_SystemFlag(int index, bool evaluation)
        //{
        //    MelonLogger.Msg($"Accept_ScenarioFlag ScenarioFlag {(Scenario.EName)index} => {evaluation}");
        //}
    }

    //[HarmonyPatch(typeof(ScenarioCondition))]
    //public static class ScenarioConditionPatch
    //{
    //    [HarmonyPostfix]
    //    [HarmonyPatch("Evaluate")]
    //    public static void Evaluate(ScenarioCondition __instance, bool __result)
    //    {
    //        MelonLogger.Msg($"ScenarioCondition Evaluate {__instance.Kind} {__instance.Index} Inverse[{__instance.Inverse}] => {__result}");
    //    }
    //}

    [HarmonyPatch(typeof(MissionQuotaRelationship))]
    public static class MissionQuotaRelationshipPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch("OnReturnField")]
        public static void PostOnReturnField(MissionQuotaRelationship __instance)
        {
            SkillTree.ELabel skillTree = __instance.m_RelationshipSO.SkillTreeID;
            FieldSkillTreeData.ELineStatus lineStatus = __instance.m_RelationshipSO.Status;

            FieldSkillTreeData.ELineStatus actualStatus = FieldCommonData.m_FieldSkillTreeData.GetLineStatus(skillTree, false);

            //MelonLogger.Msg(
            //    $"[QuotaRelationship] " +
            //    $"Quota={__instance.QuotaId}, " +
            //    $"SkillTree={skillTree}, " +
            //    $"Expected={lineStatus}, " +
            //    $"Actual={actualStatus}, " +
            //    $"Completed={SaveLoadController.Get<SaveDataMissionQuota>().IsCompleted(__instance.QuotaId)}"
            //);
        }
    }
}

