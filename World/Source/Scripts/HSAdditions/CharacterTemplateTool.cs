using Server.Gumps;
using Server.Mobiles;
using Server.Network;
using System;

namespace Server.Items
{
    public class CharacterTemplateTool : Item
    {
        [Constructable]
        public CharacterTemplateTool() : base(0x1F14)
        {
            Name = "Character Template Tool";
            Hue = 1153;
            Weight = 1.0;
        }

        public CharacterTemplateTool(Serial serial) : base(serial)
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

            from.CloseGump(typeof(CharacterTemplateToolGump));
            from.SendGump(new CharacterTemplateToolGump(from, this, 0));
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

    public class CharacterTemplateToolGump : Gump
    {
        private Mobile m_From;
        private CharacterTemplateTool m_Item;
        private int m_SelectedTemplate;

        private static readonly string CustomInstructions = "The template shown below will overwrite your current skills and stats if applied. Skills that do not contribute to the skill cap will NOT be changed. Your items, houses, pets, etc. will NOT be altered.";

        public CharacterTemplateToolGump(Mobile from, CharacterTemplateTool item, int selectedTemplate) : base(100, 100)
        {
            m_From = from;
            m_Item = item;
            m_SelectedTemplate = selectedTemplate;

            this.Closable = true;
            this.Disposable = true;
            this.Dragable = true;
            this.Resizable = false;

            // Ensure valid template index
            if (m_SelectedTemplate < 0 || m_SelectedTemplate >= CharacterTemplate.Templates.Count)
                m_SelectedTemplate = 0;

            var template = CharacterTemplate.Templates[m_SelectedTemplate];

            // Fixed Gump height
            int headerHeight = 100; // Title (20) + Instructions (50-120)
            int navigationHeight = 30; // Prev/Next buttons
            int templateNameHeight = 20; // Template name
            int descriptionHeight = 50; // Descriptionint 
            int skillsHeight = 170; // 9 rows (Skills label + 16 max in 2 columns)
            int statsHeight = 80; // 4 rows (Stats label + 3 stats)
            int footerHeight = 70; // Apply, Cancel buttons and some slop
            int totalHeight = headerHeight + navigationHeight + templateNameHeight + descriptionHeight + skillsHeight + statsHeight + footerHeight;

            AddPage(0);
            AddBackground(0, 0, 450, totalHeight, 9200);
            AddLabel(20, 20, 1153, "Character Template");
            AddHtml(20, 50, 410, 70, CustomInstructions, true, false);

            // Navigation buttons (above description, below instructions)
            int y = 120;
            AddButton(20, y, 4014, 4016, 2, GumpButtonType.Reply, 0); // Previous
            AddLabel(50, y, 1153, "Previous");
            AddButton(350, y, 4005, 4007, 3, GumpButtonType.Reply, 0); // Next
            AddLabel(380, y, 1153, "Next");

            // Template details
            y = 150;
            AddLabel(20, y, 1153, String.Format("Template: {0} ({1}/{2})", template.Name, m_SelectedTemplate + 1, CharacterTemplate.Templates.Count));
            y += 20;
            AddHtml(20, y, 410, 50, template.Description, true, false);
            y += 50;

            // Skills (up to 8 rows in first column, additional in second column)
            AddLabel(20, y, 1153, "Skills:");
            y += 20;
            if (template.Skills.Count == 0)
            {
                AddLabel(40, y, 0, "All skills set to 0");
            }
            else
            {
                int skillIndex = 0;
                foreach (var skill in template.Skills)
                {
                    int columnX = skillIndex < 8 ? 40 : 240; // First column at x=40, second at x=240
                    int columnY = skillIndex < 8 ? y + (skillIndex * 20) : y + ((skillIndex - 8) * 20);
                    if (skillIndex < 16) // Limit to 16 skills (8 per column)
                    {
                        AddLabel(columnX, columnY, 0, String.Format("{0}: {1}", skill.Key, skill.Value));
                    }
                    skillIndex++;
                }
            }
            y += 160; // Fixed height for skills (8 rows)

            // Stats
            AddLabel(20, y, 1153, "Stats:");
            y += 20;
            AddLabel(40, y, 0, String.Format("Strength: {0}", template.Strength));
            y += 20;
            AddLabel(40, y, 0, String.Format("Dexterity: {0}", template.Dexterity));
            y += 20;
            AddLabel(40, y, 0, String.Format("Intelligence: {0}", template.Intelligence));
            y += 30;

            // Apply and Cancel buttons (bottom-left and bottom-right)
            AddButton(20, y, 4023, 4025, 1, GumpButtonType.Reply, 0); // Apply
            AddLabel(50, y, 1153, "Apply Template");
            AddButton(370, y, 4017, 4019, 4, GumpButtonType.Reply, 0); // Cancel
            AddLabel(400, y, 1153, "Cancel");
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            Mobile from = sender.Mobile;

            int buttonID = info.ButtonID;

            if (buttonID == 0 || buttonID == 4) // Close or Cancel
            {
                return;
            }
            else if (buttonID == 2) // Previous
            {
                int newIndex = m_SelectedTemplate - 1;
                if (newIndex < 0)
                    newIndex = CharacterTemplate.Templates.Count - 1; // Loop to last template
                from.SendGump(new CharacterTemplateToolGump(m_From, m_Item, newIndex));
            }
            else if (buttonID == 3) // Next
            {
                int newIndex = m_SelectedTemplate + 1;
                if (newIndex >= CharacterTemplate.Templates.Count)
                    newIndex = 0; // Loop to first template
                from.SendGump(new CharacterTemplateToolGump(m_From, m_Item, newIndex));
            }
            else if (buttonID == 1) // Apply
            {
                if (m_SelectedTemplate >= 0 && m_SelectedTemplate < CharacterTemplate.Templates.Count)
                {
                    CharacterTemplate.Templates[m_SelectedTemplate].ApplyTemplate(m_From);
                }
            }
        }
    }
}