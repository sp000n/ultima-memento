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
            var tamerBard = new CharacterTemplate("Tamer Bard", 125, 100, 25, "A master of animals and music, adept at taming creatures and soothing with song.");
            tamerBard.AddSkill("AnimalTaming", 100);
            tamerBard.AddSkill("Druidism", 100);
            tamerBard.AddSkill("Veterinary", 100);
            tamerBard.AddSkill("Musicianship", 100);
            tamerBard.AddSkill("Peacemaking", 100);
            tamerBard.AddSkill("Camping", 100);
            tamerBard.AddSkill("RemoveTrap", 100);
            tamerBard.AddSkill("MagicResist", 100);
            Templates.Add(tamerBard);

            // Mage
            var mage = new CharacterTemplate("Mage", 75, 25, 125, "A powerful spellcaster with high intelligence, skilled in magery and meditation.");
            mage.AddSkill("Magery", 100);
            mage.AddSkill("Meditation", 100);
            mage.AddSkill("Wrestling", 100);
            Templates.Add(mage);

            // Warrior
            var warrior = new CharacterTemplate("Warrior", 100, 100, 25, "A strong and agile fighter, proficient in swordsmanship and combat tactics.");
            warrior.AddSkill("Swords", 100);
            warrior.AddSkill("Tactics", 100);
            warrior.AddSkill("Anatomy", 100);
            warrior.AddSkill("Healing", 100);
            Templates.Add(warrior);

            // Necromancer
            var necromancer = new CharacterTemplate("Necromancer", 60, 60, 105, "A dark mage skilled in necromancy and spirit communication.");
            necromancer.AddSkill("Necromancy", 100);
            necromancer.AddSkill("SpiritSpeak", 100);
            necromancer.AddSkill("Meditation", 100);
            CharacterTemplate.Templates.Add(necromancer);

            // Warrior - Archer
            var warriorarcher = new CharacterTemplate("Warrior-Archer", 80, 120, 25, "A sharpshooter excelling in ranged combat and precision.");
            warriorarcher.AddSkill("Archery", 100);
            warriorarcher.AddSkill("Tactics", 100);
            warriorarcher.AddSkill("Anatomy", 100);
            warriorarcher.AddSkill("Healing", 100);
            CharacterTemplate.Templates.Add(warriorarcher);

            // Warrior - Fencer
            var warriorfencer = new CharacterTemplate("Warrior-Fencer", 80, 120, 25, "A sharpshooter excelling in ranged combat and precision.");
            warriorfencer.AddSkill("Fencing", 100);
            warriorfencer.AddSkill("Tactics", 100);
            warriorfencer.AddSkill("Anatomy", 100);
            warriorfencer.AddSkill("Healing", 100);
            CharacterTemplate.Templates.Add(warriorfencer);

            var testTemplate = new CharacterTemplate("Test Template", 80, 80, 65, "A template with many skills for testing.");
            testTemplate.AddSkill("Magery", 100);
            testTemplate.AddSkill("Meditation", 100);
            testTemplate.AddSkill("Wrestling", 100);
            testTemplate.AddSkill("Tactics", 100);
            testTemplate.AddSkill("Anatomy", 100);
            testTemplate.AddSkill("Healing", 100);
            testTemplate.AddSkill("Swords", 100);
            testTemplate.AddSkill("Archery", 100);
            testTemplate.AddSkill("Taming", 100); // 9th skill, should appear in second column
            CharacterTemplate.Templates.Add(testTemplate);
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