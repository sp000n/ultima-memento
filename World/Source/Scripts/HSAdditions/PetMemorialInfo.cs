using System;
using System.Collections.Generic;
using Server;
using Server.Mobiles;

public class PetMemorialInfo
{
    public string PetName;
    public string OwnerName;
    public int Body;
    public int Hue;
    public int Hits, Mana, Stam;
    public int Karma, Fame;
    public Dictionary<string, double> Skills;
    public DateTime MemorializedOn;
    public string PetMemorialEpitaph;
    public PetMemorialPose Pose;
    public PetMemorialMaterial Material;

    public PetMemorialInfo(BaseCreature pet, Mobile owner)
    {
        PetName = pet.Name;
        OwnerName = owner.Name;
        Body = pet.Body;
        Hue = pet.Hue;
        Hits = pet.Hits;
        Mana = pet.Mana;
        Stam = pet.Stam;
        Karma = pet.Karma;
        Fame = pet.Fame;
        MemorializedOn = DateTime.UtcNow;
        PetMemorialEpitaph = "";
        Pose = PetMemorialPose.Standing;
        Material = PetMemorialMaterial.OriginalHue;
        Skills = new Dictionary<string, double>();
        for (int i = 0; i < pet.Skills.Length; i++)
        {
            Skill s = pet.Skills[i];
            if (s != null && !string.IsNullOrEmpty(s.Name))
                Skills[s.Name] = s.Value;
        }
    }

    public PetMemorialInfo() { }

    public void Serialize(GenericWriter writer)
    {
        writer.Write(PetName);
        writer.Write(OwnerName);
        writer.Write(Body);
        writer.Write(Hue);
        writer.Write(Hits);
        writer.Write(Mana);
        writer.Write(Stam);
        writer.Write(Karma);
        writer.Write(Fame);
        writer.Write(MemorializedOn);
        writer.Write(PetMemorialEpitaph);
        writer.Write((int)Pose);
        writer.Write((int)Material);
        writer.Write(Skills.Count);
        foreach (var kvp in Skills)
        {
            writer.Write(kvp.Key);
            writer.Write(kvp.Value);
        }
    }

    public void Deserialize(GenericReader reader)
    {
        PetName = reader.ReadString();
        OwnerName = reader.ReadString();
        Body = reader.ReadInt();
        Hue = reader.ReadInt();
        Hits = reader.ReadInt();
        Mana = reader.ReadInt();
        Stam = reader.ReadInt();
        Karma = reader.ReadInt();
        Fame = reader.ReadInt();
        MemorializedOn = reader.ReadDateTime();
        PetMemorialEpitaph = reader.ReadString();
        Pose = (PetMemorialPose)reader.ReadInt();
        Material = (PetMemorialMaterial)reader.ReadInt();int count = reader.ReadInt();
        Skills = new Dictionary<string, double>();
        for (int i = 0; i < count; i++)
        {
            string name = reader.ReadString();
            double value = reader.ReadDouble();
            Skills[name] = value;
        }
    }
}

public enum PetMemorialPose { Standing, Sleeping }
public enum PetMemorialMaterial { OriginalHue, Marble, Granite }