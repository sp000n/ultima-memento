using Server.Mobiles;
using System;
using System.Collections.Generic;

namespace Server.Mobiles
{
    public class CharacterTemplate
    {
        public string Name { get; private set; }
        public int Strength { get; private set; }
        public int Dexterity { get; private set; }
        public int Intelligence { get; private set; }
        public string Description { get; private set; }
        public Dictionary<string, int> Skills { get; private set; }

        internal static readonly List<CharacterTemplate> Templates = new List<CharacterTemplate>();

        static CharacterTemplate()
        {
            // Fresh Start
            var freshStart = new CharacterTemplate("Fresh Start", 60, 60, 60, "A blank slate with all skills set to zero, perfect for starting anew with balanced stats.");
            Templates.Add(freshStart);

            // Tamer Bard
            var tamerPure = new CharacterTemplate("Pure Tamer", 125, 100, 25, "A master of animals.");
            tamerPure.AddSkill("AnimalTaming", 100);
            tamerPure.AddSkill("Druidism", 100);
            tamerPure.AddSkill("Veterinary", 100);
            tamerPure.AddSkill("Herding", 100);
            // The basics.
            tamerPure.AddSkill("Camping", 100);
            tamerPure.AddSkill("Searching", 100);
            tamerPure.AddSkill("RemoveTrap", 80);
            tamerPure.AddSkill("MagicResist", 80);
            // The loot rolls.
            tamerPure.AddSkill("ArmsLore", 60);
            tamerPure.AddSkill("Mercantile", 60);
            tamerPure.AddSkill("Tasting", 60);
            Templates.Add(tamerPure);
            // 940 Total.

            // Stealth Ranged
            var stealthRanged = new CharacterTemplate("Stealth Ranged Assassin", 130, 100, 20, "Death from the shadows and all that.");
            stealthRanged.AddSkill("Hiding", 100);
            stealthRanged.AddSkill("Stealth", 100);
            stealthRanged.AddSkill("Anatomy", 100);
            stealthRanged.AddSkill("Marksmanship", 100);
            stealthRanged.AddSkill("Healing", 80);
            // The basics.
            stealthRanged.AddSkill("Camping", 100);
            stealthRanged.AddSkill("Searching", 100);
            stealthRanged.AddSkill("RemoveTrap", 100);
            // The loot rolls.
            stealthRanged.AddSkill("ArmsLore", 60);
            stealthRanged.AddSkill("Mercantile", 60);
            stealthRanged.AddSkill("Tasting", 60);
            Templates.Add(stealthRanged);
            // 1000 Total.

            // Stealth Fencing
            var stealthFencing = new CharacterTemplate("Stealth Fencing Assassin", 130, 100, 20, "Death from the shadows and all that.");
            stealthFencing.AddSkill("Hiding", 100);
            stealthFencing.AddSkill("Stealth", 100);
            stealthFencing.AddSkill("Anatomy", 100);
            stealthFencing.AddSkill("Fencing", 100);
            stealthFencing.AddSkill("Healing", 80);
            // The basics.
            stealthFencing.AddSkill("Camping", 100);
            stealthFencing.AddSkill("Searching", 100);
            stealthFencing.AddSkill("RemoveTrap", 100);
            // The loot rolls.
            stealthFencing.AddSkill("ArmsLore", 60);
            stealthFencing.AddSkill("Mercantile", 60);
            stealthFencing.AddSkill("Tasting", 60);
            Templates.Add(stealthFencing);
            // 1000 Total.

            // Stealth Macer
            var stealthMacer = new CharacterTemplate("Stealth Bludgeoning Assassin", 130, 100, 20, "Death by blackjack.");
            stealthMacer.AddSkill("Hiding", 100);
            stealthMacer.AddSkill("Stealth", 100);
            stealthMacer.AddSkill("Anatomy", 100);
            stealthMacer.AddSkill("Bludgeoning", 100);
            stealthMacer.AddSkill("Healing", 80);
            // The basics.
            stealthMacer.AddSkill("Camping", 100);
            stealthMacer.AddSkill("Searching", 100);
            stealthMacer.AddSkill("RemoveTrap", 100);
            // The loot rolls.
            stealthMacer.AddSkill("ArmsLore", 60);
            stealthMacer.AddSkill("Mercantile", 60);
            stealthMacer.AddSkill("Tasting", 60);
            Templates.Add(stealthMacer);
            // 1000 Total.

            // StealthMage
            var stealthMage = new CharacterTemplate("Stealth Mage", 100, 50, 100, "Death from the shadows and all that.");
            stealthMage.AddSkill("Hiding", 100);
            stealthMage.AddSkill("Stealth", 100);
            stealthMage.AddSkill("Anatomy", 100);
            stealthMage.AddSkill("FistFighting", 100);

            stealthMage.AddSkill("Magery", 100);
            stealthMage.AddSkill("Psychology", 100);
            stealthMage.AddSkill("Meditation", 80);
            // The basics.
            stealthMage.AddSkill("RemoveTrap", 80);
            stealthMage.AddSkill("MagicResist", 60);
            // The loot rolls.
            stealthMage.AddSkill("ArmsLore", 60);
            stealthMage.AddSkill("Mercantile", 60);
            stealthMage.AddSkill("Tasting", 60);
            Templates.Add(stealthMage);
            // 1000 Total.

        }

        public CharacterTemplate(string name, int str, int dex, int intel, string description)
        {
            Name = name;
            Strength = str;
            Dexterity = dex;
            Intelligence = intel;
            Description = description;
            Skills = new Dictionary<string, int>();
        }

        public void AddSkill(string skillName, int value)
        {
            Skills.Add(skillName, value);
        }

        public void ApplyTemplate(Mobile from)
        {
            // Reset non-secondary skills
            for (int i = 0; i < from.Skills.Length; i++)
            {
                if (!from.Skills[i].IsSecondarySkill())
                    from.Skills[i].Base = 0;
            }

            // Apply template skills
            foreach (var skill in Skills)
            {
                SkillName skillName;
                if (Enum.TryParse(skill.Key, true, out skillName))
                {
                    from.Skills[skillName].Base = skill.Value;
                }
                else
                {
                    from.SendMessage(String.Format("Warning: Skill '{0}' not found.", skill.Key));
                }
            }

            // Apply stats
            from.RawStr = Strength;
            from.RawDex = Dexterity;
            from.RawInt = Intelligence;

            // Update vitals
            from.Hits = from.HitsMax;
            from.Mana = from.ManaMax;
            from.Stam = from.StamMax;

            from.SendMessage("Your template has been applied!");
        }
    }
}