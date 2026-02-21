
using Server;
using System.Collections.Generic;
using Server.ContextMenus;


public class PetMemorialStatue : Mobile
{
    private PetMemorialInfo _info;
    public PetMemorialStatue(PetMemorialInfo info)
    {
        _info = info;

        Name = string.Format("{0}'s Memorial", info.PetName);
        Body = info.Body;
        Hue = GetMaterialHue(info.Material, info.Hue);
        CantWalk = true;
        Blessed = true;
        Frozen = true;
        Direction = Direction.South;
    }

    public PetMemorialStatue(Serial serial) : base(serial) { }
    public override void OnDoubleClick(Mobile from)
    {
        from.SendGump(new PetMemorialPlaqueGump(_info));
    }

    private int GetMaterialHue(PetMemorialMaterial material, int originalHue)
    {
        switch (material)
        {
            case PetMemorialMaterial.Marble:
                return 1150;
            case PetMemorialMaterial.Granite:
                return 2406;
            default:
                return originalHue;
        }
    }
    private class PetMemorialPlaqueEntry : ContextMenuEntry
{
    private Mobile _from;
    private PetMemorialStatue _statue;

    public PetMemorialPlaqueEntry(Mobile from, PetMemorialStatue statue) : base(6127)
    {
        _from = from;
        _statue = statue;
    }

    public override void OnClick()
    {
        _from.SendGump(new PetMemorialPlaqueGump(_statue._info));
    }
}
private class PetMemorialOwnerEntry : ContextMenuEntry
    {
        private Mobile _from;
        private PetMemorialStatue _statue;

        public PetMemorialOwnerEntry(Mobile from, PetMemorialStatue statue) : base(6127) // "Customize Memorial"
        {
            _from = from;
            _statue = statue;
        }

        public override void OnClick()
        {
            _from.SendGump(new PetMemorialOwnerGump(_statue._info));
        }
    }

    public override void GetContextMenuEntries(Mobile from, List<ContextMenuEntry> list)
    {
        base.GetContextMenuEntries(from, list);

        if (from != null && from.Name == _info.OwnerName)
        {
            list.Add(new PetMemorialPlaqueEntry(from, this));
            list.Add(new PetMemorialOwnerEntry(from, this));
        }
    }

    public override void Serialize(GenericWriter writer)
    {
        base.Serialize(writer);
        writer.Write((int)0);
        _info.Serialize(writer);
    }

    public override void Deserialize(GenericReader reader)
    {
        base.Deserialize(reader);
        int version = reader.ReadInt();
        _info = new PetMemorialInfo(null, null);
        _info.Deserialize(reader);
    }
}