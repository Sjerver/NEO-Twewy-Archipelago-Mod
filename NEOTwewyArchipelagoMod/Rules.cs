using Il2Cpp;
using Il2CppMaster;
using Il2CppSystem.Runtime.Remoting.Messaging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static Il2Cpp.TextConstants;


namespace NEOTwewyArchipelagoMod
{
    public abstract class Rule
    {
        public abstract bool Resolve();

        public override abstract string ToString();

        public abstract string GetResolutionString();

        protected string GetHexColor()
        {
            Color itemColor = new Color(1, 0, 0);
            if (Resolve())
            {
                itemColor = new Color(0, 1, 0);
            }
            return $"#{(int)(itemColor.r * 255):X2}{(int)(itemColor.g * 255):X2}{(int)(itemColor.b * 255):X2}";
        }

        protected string GetHexColor(bool condition)
        {
            Color itemColor = new Color(1, 0, 0);
            if (condition)
            {
                itemColor = new Color(0, 1, 0);
            }
            return $"#{(int)(itemColor.r * 255):X2}{(int)(itemColor.g * 255):X2}{(int)(itemColor.b * 255):X2}";
        }
    }
    
    /// <summary>
    /// Check if you can reach a region aka Day only for now
    /// </summary>
    public class CanReachRegion : Rule
    {
        public string regionName { get; set; }

        
        public CanReachRegion(string regName)
        {
            regionName = regName;
        }
        public override bool Resolve()
        {
            return RuleInterpreter.CanReachRegion(regionName);
        }

        public override string ToString()
        {
            return $"Can Reach {regionName}";
        }

        public override string GetResolutionString()
        {
            string parts = "Can reach ";
            parts += $"<color={GetHexColor()}>{regionName}</color>";
            return parts;
        }
    }

    /// <summary>
    /// Combine multiple rules with OR
    /// </summary>
    public class Or : Rule
    {
        public Rule[] rules;
        public Or(params Rule[] rule_list)
        {
            rules = rule_list;
        }
        public override bool Resolve()
        {
            var bools = from rule in rules select rule.Resolve();
            return rules.Any(rule => rule.Resolve());
        }
        public override string ToString()
        {
            return $"Or({rules})";
        }
        public override string GetResolutionString()
        {
            string parts = "";
            foreach(Rule rule in rules)
            {
                parts += $"({rule.GetResolutionString()}) | ";
            }
            parts = parts.Remove(parts.Length - 1);
            return parts;
        }
    }
    /// <summary>
    /// Combine multiple rules with AND
    /// </summary>
    public class And : Rule
    {
        public Rule[] rules;
        public And(params Rule[] rule_list)
        {
            rules = rule_list;
        }

        public And(List<Rule> rule_list)
        {
            rules = rule_list.ToArray();
        }
        public override bool Resolve()
        {
            var bools = from rule in rules select rule.Resolve();
            return rules.All(rule => rule.Resolve());
        }
        public override string ToString()
        {
            return $"And({rules})";
        }

        public override string GetResolutionString()
        {
            string parts = "";
            foreach (Rule rule in rules)
            {
                parts += $"({rule.GetResolutionString()}) & ";
            }
            parts = parts.Remove(parts.Length - 1);
            return parts;
        }
    }
    /// <summary>
    /// Does the player have all of the items
    /// </summary>
    public class HasAll : Rule
    {
        public string[] item_names;
        public HasAll(params string[] items)
        {
            item_names = items;
        }
        public override bool Resolve()
        {
            return item_names.All(item => RuleInterpreter.Has(item));
        }
        public override string ToString()
        {
            return $"HasAll({item_names})";
        }

        public override string GetResolutionString()
        {
            string parts = "HasAll(";
            foreach (string item in item_names)
            {
                Has newRule = new Has(item);
                parts += $"{newRule.GetResolutionString()},";
            }
            parts = parts.Remove(parts.Length - 1);
            parts += ")";
            return parts;
        }
    }
    /// <summary>
    /// Does the player have the specified amount of the item
    /// </summary>
    public class Has : Rule
    {
        public string item_name;
        public int count;
        public Has(string item, int c = 1)
        {
            item_name = item;
            count = c;
        }
        public override bool Resolve()
        {
            return RuleInterpreter.Has(item_name, count);
        }
        public override string ToString()
        {
            return $"Has({item_name})";
        }
        public override string GetResolutionString()
        {
            string parts = "";
            parts += $"<color={GetHexColor()}>{item_name}</color>";
            return parts;
        }
    }
    /// <summary>
    /// Does the player have the specified amount of a group of items
    /// </summary>
    public class HasGroup : Rule
    {
        public string item_name_group;
        public int count;
        public HasGroup(string group, int c = 1)
        {
            item_name_group = group;
            count = c;
        }
        public override bool Resolve()
        {
            int currentCount = 0;
            foreach (string item_name in NEOTwewyDataManager.ITEM_GROUPS[item_name_group])
            {
                if (RuleInterpreter.Has(item_name))
                {
                    currentCount++;
                }
            }

            return currentCount >= count;
        }
        public override string ToString()
        {
            return $"HasGroup({item_name_group})";
        }

        public override string GetResolutionString()
        {
            string parts = $"HasGroup(<color={GetHexColor()}>{item_name_group}</color>)";
            parts += $"=> Require <color={GetHexColor()}>{count}</color> of [";
            foreach (string item_name in NEOTwewyDataManager.ITEM_GROUPS[item_name_group])
            {
                Has newRule = new Has(item_name);
                parts += $"{newRule.GetResolutionString()},";
            }
            parts = parts.Remove(parts.Length - 1);
            parts += "]";
            return parts;
        }
    }

    public class True_ : Rule
    {
        public override bool Resolve()
        {
            return true;
        }

        public override string ToString()
        {
            return $"True_()";
        }

        public override string GetResolutionString()
        {
            return "";
        }
    }

    public class AllSlotsBrand : Rule
    {
        public string brand;
        public AllSlotsBrand(string brand)
        {
            this.brand = brand;
        }

        public override bool Resolve()
        {
            return RuleInterpreter.AllSlotsBrand(brand);
        }

        public override string ToString()
        {
            return $"AllSlotsBrand({brand})";
        }

        public override string GetResolutionString()
        {
            string parts = $"AllSlotsBrand(<color={GetHexColor()}>{brand}</color>)";
            Brand.ELabel brandLabel = (Brand.ELabel)NEOTwewyDataManager.item_data[$"Progressive VIP {brand}"].id;

            Dictionary<CostumeSlot.ELabel, List<Costume>> categories = new Dictionary<CostumeSlot.ELabel, List<Costume>>();
            var costumes = MasterDataBase<Costume>.Array;
            foreach (Costume costume in costumes)
            {
                if (costume.Brand == brandLabel)
                {
                    if (!categories.Keys.Contains(costume.SlotType))
                    {
                        categories[costume.SlotType] = new List<Costume>();
                    }
                    categories[costume.SlotType].Add(costume);
                }

            }

            List<Costume> total_top = categories[CostumeSlot.ELabel.Tops].Concat(categories[CostumeSlot.ELabel.TopsAndBottoms]).ToList();
            List<Costume> total_bottom = categories[CostumeSlot.ELabel.Bottoms].Concat(categories[CostumeSlot.ELabel.TopsAndBottoms]).ToList();

            Dictionary<string, List<Costume>> category_lists = new()
            {
                {"Headgear", categories[CostumeSlot.ELabel.Head]},
                {"Top", total_top},
                {"Bottom", total_bottom},
                {"Shoes", categories[CostumeSlot.ELabel.Shoes]},
                {"Accessory", categories[CostumeSlot.ELabel.Accessory]},

            };

            foreach(KeyValuePair<string, List<Costume>>  pair in category_lists)
            {
                parts += $"=> {pair.Key}: [";
                foreach (Costume costume in pair.Value)
                {
                    if (NEOTwewyDataManager.TryGetName((int)costume.mItemId, ItemType.AllItems, out string name))
                    {
                        Has newRule = new Has(name);
                        parts += $"{newRule.GetResolutionString()},";
                    }
                    else
                    {
                        parts += "$UNKNOWN,";
                    }
                }
                parts += "]\n";
            }
            return parts;
        }
    }
}
