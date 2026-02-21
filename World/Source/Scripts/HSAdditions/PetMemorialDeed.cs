
using Server;
using Server.Mobiles;
using Server.Targeting;

public class PetMemorialDeed : Item
{
    private PetMemorialInfo _info;

    [Constructable]
    public PetMemorialDeed() : base(0x14F0) // Scroll graphic
    {
        Name = "Pet Memorial Deed";
        Weight = 1.0;
    }
    public PetMemorialDeed(Serial serial) : base(serial) { }
    
    public PetMemorialDeed(PetMemorialInfo info) : this()
    {
        _info = info;
        Name = string.Format("Filled Pet Memorial Deed ({0})", info.PetName);
    }

    public override void OnDoubleClick(Mobile from)
    {
        if (!IsChildOf(from.Backpack))
        {
            from.SendMessage("This must be in your backpack.");
            return;
        }

        if (_info == null)
        {
            from.SendMessage("Target the pet you wish to memorialize.");
            from.Target = new PetMemorialTarget(this);
        }
        else
        {
            from.SendMessage("Target the location to place the statue.");
            from.Target = new PetMemorialPlacementTarget(this, _info);
        }
    }

    public void FillFromPet(BaseCreature pet, Mobile owner)
    {
        _info = new PetMemorialInfo(pet, owner);
        pet.Delete();
        Name = string.Format("Filled Pet Memorial Deed ({0})", _info.PetName);
    }

    public override void Serialize(GenericWriter writer)
    {
        base.Serialize(writer);
        writer.Write((int)0); // version
        writer.Write(_info != null);
        if (_info != null)
            _info.Serialize(writer);
    }

    public override void Deserialize(GenericReader reader)
    {
        base.Deserialize(reader);
        int version = reader.ReadInt();
        if (reader.ReadBool())
        {
            _info = new PetMemorialInfo(null, null);
            _info.Deserialize(reader);
        }
    }
}
public class PetMemorialTarget : Target
{
    private PetMemorialDeed _deed;

    public PetMemorialTarget(PetMemorialDeed deed) : base(10, false, TargetFlags.None)
    {
        _deed = deed;
    }

    protected override void OnTarget(Mobile from, object targeted)
    {
        BaseCreature pet = targeted as BaseCreature;
        if (pet != null && pet.Controlled && pet.ControlMaster == from)
        {
            _deed.FillFromPet(pet, from);
            from.SendMessage("Your pet has been memorialized.");
        }
        else
        {
            from.SendMessage("That is not a valid pet.");
        }
    }
}

public class PetMemorialPlacementTarget : Target
{
    private PetMemorialDeed _deed;
    private PetMemorialInfo _info;

    public PetMemorialPlacementTarget(PetMemorialDeed deed, PetMemorialInfo info) : base(10, true, TargetFlags.None)
    {
        _deed = deed;
        _info = info;
    }

protected override void OnTarget(Mobile from, object targeted)
{
    IPoint3D point = targeted as IPoint3D;
    if (point != null)
    {
        Map map = from.Map;
        Point3D loc = new Point3D(point);

        // Optional: validate location here

        PetMemorialStatue statue = new PetMemorialStatue(_info);
        statue.MoveToWorld(loc, map);
        from.SendMessage("Your pet's statue has been placed.");
        _deed.Delete();
    }
}

}