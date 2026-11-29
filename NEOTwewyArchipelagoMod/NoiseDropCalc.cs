using Il2Cpp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEOTwewyArchipelagoMod
{
    public static class DropRateCalc
    {
        public static int currentMaxDropRate = 0;

        public static bool DropRateReached(ArchipelagoLocationID locationID)
        {

            if (Core.save.TryGetArchipelagoItem(locationID, out var item))
            {
                //Check difficulty:
                if (item.locationName.Contains("HARD Drop") && !SaveLoadController.Get<SaveDataSkill>().GetIsSkill(Il2CppMaster.Skill.ELabel.Difficulty_Hard))
                {
                    //MelonLogger.Msg($"{item.locationName} hard mode not unlocked");
                    return false;
                }
                else if (item.locationName.Contains("EASY Drop") && !SaveLoadController.Get<SaveDataSkill>().GetIsSkill(Il2CppMaster.Skill.ELabel.Difficulty_Easy))
                {
                    //MelonLogger.Msg($"{item.locationName} easy mode not unlocked");
                    return false;
                }
                else if (item.locationName.Contains("ULTIMATE Drop") && !SaveLoadController.Get<SaveDataSkill>().GetIsSkill(Il2CppMaster.Skill.ELabel.Difficulty_Ultimate))
                {
                    //MelonLogger.Msg($"{item.locationName} ultimate mode not unlocked");
                    return false;
                }


                if (Core.save.TryGetNoiseDropInfo(item.locationName, out NoiseDropInfo info))
                {
                    Recalculate(info);
                    //MelonLogger.Msg($"{item.locationName}: {info.min_drop_multiplier} >= {currentMaxDropRate} -> {info.min_drop_multiplier <= currentMaxDropRate} ");
                    if (info.min_drop_multiplier <= currentMaxDropRate)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }

            //These locations should not care about calculation?
            return true;
        }

        public static void Recalculate(NoiseDropInfo info)
        {
            double drop_multiplier = 1.0;

            double level_multiplier = 1.0;
            SaveDataSkill saveDataSkill = SaveLoadController.Get<SaveDataSkill>();
            NEOTwewyItemData plentifulPins = NEOTwewyDataManager.item_data["Plentiful Pins"];
            if (saveDataSkill.GetIsSkillData(plentifulPins.id)){
                level_multiplier += 0.1;
            }
            foreach(int id in plentifulPins.sameSkill)
            {
                if (saveDataSkill.GetIsSkillData(id))
                {
                    level_multiplier += 0.1;
                }
            }


            drop_multiplier = level_multiplier * NEOTwewyDataManager.EXPECTED_LEVEL_PER_REGION[Core.furthestDayReached];

            //TODO: threads drop rate calc real [including "slot" check also needed in archipelago logic or at most chara check]


            //Chain length
            int chain_length = 1;
            NEOTwewyItemData chainExtender = NEOTwewyDataManager.item_data["Chain Extender"];
            NEOTwewyItemData bossyNoise = NEOTwewyDataManager.item_data["Bossy Noise"];
            if (info.chainable && (!info.blue_noise || (info.blue_noise && saveDataSkill.GetIsSkillData(bossyNoise.id))))
            {//self.chainable and(not self.blue_noise or(self.blue_noise and inventory["Bossy Noise"] > 0)):
                chain_length = 5;
                bool atLeastOneExtension = false;
                if (saveDataSkill.GetIsSkillData(chainExtender.id))
                {
                    atLeastOneExtension = true;
                }
                foreach (int id in chainExtender.sameSkill)
                {
                    if (saveDataSkill.GetIsSkillData(id))
                    {
                        atLeastOneExtension = true;
                        break;
                    }
                }

                if (atLeastOneExtension)
                {
                    //Since everything above a 10-chain is unrealistic in a lot of areas
                    chain_length += 5;
                }
                    
            }



            drop_multiplier *= chain_length;



            //TODO: killer remix

            currentMaxDropRate = (int)Math.Floor(drop_multiplier);
            //MelonLogger.Msg($"currentMaxDropRate {currentMaxDropRate}");

        }
    }
}
