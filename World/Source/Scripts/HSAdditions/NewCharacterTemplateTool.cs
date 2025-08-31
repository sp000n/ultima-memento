// TODOs
// - Add configuration variables for World\Info\Scripts\Settings.cs (how many skills to change and to what degree)
// - Insert into new character backpack.
// - Self-delete if not in starting area with shard greeter (gypsy woman).


using Server.Gumps;
using Server.Network;
using System;
using System.Collections.Generic;

namespace Server.Items
{
    public class NewCharacterTemplateTool : Item
    {
        [Constructable]
        public NewCharacterTemplateTool() : base(0x1F14) // Item ID for a recall rune
        {
            Name = "New Character Template Tool";
            Hue = 1153;
            Weight = 1.0;
        }

        public NewCharacterTemplateTool(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!from.InRange(this.GetWorldLocation(), 2))
            {
                from.SendMessage("You are too far away to use that.");
                return;
            }

            if (!from.Alive)
            {
                from.SendMessage("You must be alive to use this item.");
                return;
            }

            // Send the GUMP to the player
            from.CloseGump(typeof(SkillSelectionGump));
            from.SendGump(new SkillSelectionGump(from, this));
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0); // Version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class SkillSelectionGump : Gump
    {
        private Mobile m_From;
        private NewCharacterTemplateTool m_Item;
        private int[] m_SelectedSkills; // Tracks selected skill indices

        // Configurable settings (edit these values)
        private static int MaxNewCharSkills = MySettings.S_MaxNewCharSkills > 10 ? 10 : MySettings.S_MaxNewCharSkills; // Number of skills to select
        private static double NewCharTemplateSkillLevel = MySettings.S_NewCharTemplateSkillLevel > 80.0 ? 80.0 : MySettings.S_NewCharTemplateSkillLevel; // Value to set selected skills

        // Placeholder for custom instructions (edit this string, variables are included)
        private static readonly string CustomInstructions = string.Format(
            "You have made many choices and now visit an old favorite - the starting template. Here, select up to {0} skills which represent your character's studies, training, and experience up to this point. They will be set to {1} while all others will be zeroed. Consider your character's origin story and how you intend to play. Roleplay and theorycraft to your heart's content. Then choose. Choose wisely.",
            MaxNewCharSkills, NewCharTemplateSkillLevel);

        // Editable list of excluded skills (add or remove SkillName values here)
        private static readonly SkillName[] ExcludedSkills = new SkillName[]
        {
            SkillName.Imbuing,
            SkillName.Mysticism,
            SkillName.Throwing
        };

        public SkillSelectionGump(Mobile from, NewCharacterTemplateTool item) : this(from, item, new int[0])
        {
        }

        public SkillSelectionGump(Mobile from, NewCharacterTemplateTool item, int[] selectedSkills) : base(50, 50)
        {
            m_From = from;
            m_Item = item;
            m_SelectedSkills = selectedSkills;

            AddPage(0);
            AddBackground(0, 0, 600, 670, 9270);
            AddLabel(20, 20, 1153, string.Format("The Starting Template    (use it before speaking with the gypsy)"));

            // Add custom instructions (word-wrapped, increased height)
            AddHtml(20, 50, 560, 100, CustomInstructions, true, false); // Word-wraps within 560x100 area

            // Get all skills from SkillName enum, exclude specified ones, and sort alphabetically
            SkillName[] skills = (SkillName[])System.Enum.GetValues(typeof(SkillName));
            List<SkillName> availableSkills = new List<SkillName>(skills);
            foreach (SkillName excluded in ExcludedSkills)
            {
                availableSkills.Remove(excluded);
            }
            SkillName[] sortedSkills = availableSkills.ToArray();
            Array.Sort(sortedSkills, (a, b) => string.Compare(a.ToString(), b.ToString(), StringComparison.Ordinal));
            int totalSkills = sortedSkills.Length;

            // Create 4x15 grid for skills
            int columnWidth = 140; // Width per column
            int rowHeight = 25; // Height per row
            int startY = 160; // Start of grid (shifted down for larger HTML box)
            int skillIndex = 0;

            for (int row = 0; row < 15; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    if (skillIndex >= totalSkills)
                        break;

                    SkillName skill = sortedSkills[skillIndex];
                    int originalIndex = Array.IndexOf(skills, skill);
                    if (Array.IndexOf(m_SelectedSkills, originalIndex) < 0) // Only show unselected skills
                    {
                        int x = 20 + (col * columnWidth);
                        int y = startY + (row * rowHeight);
                        AddButton(x, y, 4005, 4007, 100 + originalIndex, GumpButtonType.Reply, 0); // Select button
                        AddLabel(x + 30, y, 1153, skill.ToString()); // Bright blue hue
                    }
                    skillIndex++;
                }
            }

            // Display selected skills in 3 columns
            AddLabel(200, 530, 1153, "Selected Skills:");
            int selectedY = 560;
            int selectedColumnWidth = 180; // Width for each column
            for (int i = 0; i < m_SelectedSkills.Length; i++)
            {
                int selSkillIndex = m_SelectedSkills[i];
                if (selSkillIndex >= 0 && selSkillIndex < skills.Length)
                {
                    SkillName skill = skills[selSkillIndex];
                    int col = i < 3 ? 0 : i < 6 ? 1 : 2; // column split, third column can overrun a bit if over 9 skills allowed
                    int row = i < 3 ? i : i < 6 ? (i - 3) : (i - 6);
                    int x = 20 + (col * selectedColumnWidth);
                    int y = selectedY + (row * rowHeight);
                    AddButton(x, y, 4017, 4019, 200 + selSkillIndex, GumpButtonType.Reply, 0); // Remove button
                    AddLabel(x + 30, y, 1153, skill.ToString()); // Bright blue hue
                }
            }

            // Submit and Cancel buttons
            AddButton(200, 630, 4005, 4007, 1, GumpButtonType.Reply, 0); // Submit
            AddLabel(235, 630, 0, "Submit");
            AddButton(300, 630, 4017, 4019, 0, GumpButtonType.Reply, 0); // Cancel
            AddLabel(335, 630, 0, "Cancel");
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            if (m_Item == null || m_Item.Deleted || !m_From.InRange(m_Item.GetWorldLocation(), 2))
            {
                m_From.SendMessage("The item is no longer available.");
                return;
            }

            SkillName[] skills = (SkillName[])System.Enum.GetValues(typeof(SkillName));
            int buttonID = info.ButtonID;

            if (buttonID == 1) // Submit
            {
                if (m_SelectedSkills.Length > MaxNewCharSkills)
                {
                    m_From.SendMessage(string.Format("You may select up to {0} skills.", MaxNewCharSkills));
                    m_From.SendGump(new SkillSelectionGump(m_From, m_Item, m_SelectedSkills)); // Reopen GUMP
                    return;
                }

                // Set all skills to 0, then set selected skills to the specified value
                for (int i = 0; i < skills.Length; i++)
                {
                    m_From.Skills[skills[i]].Base = 0.0;
                }
                foreach (int skillIndex in m_SelectedSkills)
                {
                    if (skillIndex >= 0 && skillIndex < skills.Length)
                    {
                        SkillName skill = skills[skillIndex];
                        m_From.Skills[skill].Base = NewCharTemplateSkillLevel;
                    }
                }

                m_From.SendMessage(string.Format("Your selected skills have been set to {0}, and all others reset to 0!", NewCharTemplateSkillLevel));
                m_From.PublicOverheadMessage(MessageType.Regular, 1153, false, "I have made many wise decisions thus far!");
                m_From.CloseGump(typeof(SkillSelectionGump)); // Close GUMP
            }
            else if (buttonID >= 100 && buttonID < 200) // Select skill
            {
                int skillIndex = buttonID - 100;
                if (skillIndex >= 0 && skillIndex < skills.Length && m_SelectedSkills.Length < MaxNewCharSkills && Array.IndexOf(m_SelectedSkills, skillIndex) < 0)
                {
                    // Add skill to selected list
                    int[] newSelected = new int[m_SelectedSkills.Length + 1];
                    Array.Copy(m_SelectedSkills, newSelected, m_SelectedSkills.Length);
                    newSelected[m_SelectedSkills.Length] = skillIndex;
                    m_From.SendGump(new SkillSelectionGump(m_From, m_Item, newSelected));
                }
                else
                {
                    m_From.SendMessage(string.Format("You can only select up to {0} skills.", MaxNewCharSkills));
                    m_From.SendGump(new SkillSelectionGump(m_From, m_Item, m_SelectedSkills));
                }
            }
            else if (buttonID >= 200 && buttonID < 300) // Remove skill
            {
                int skillIndex = buttonID - 200;
                if (Array.IndexOf(m_SelectedSkills, skillIndex) >= 0)
                {
                    // Remove skill from selected list
                    int[] newSelected = new int[m_SelectedSkills.Length - 1];
                    int newIndex = 0;
                    for (int i = 0; i < m_SelectedSkills.Length; i++)
                    {
                        if (m_SelectedSkills[i] != skillIndex)
                            newSelected[newIndex++] = m_SelectedSkills[i];
                    }
                    m_From.SendGump(new SkillSelectionGump(m_From, m_Item, newSelected));
                }
                else
                {
                    m_From.SendGump(new SkillSelectionGump(m_From, m_Item, m_SelectedSkills));
                }
            }
            else // Cancel or invalid button, close GUMP
            {
                m_From.CloseGump(typeof(SkillSelectionGump));
            }
        }
    }
}