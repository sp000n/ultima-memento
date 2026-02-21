using Server.Gumps;
using Server;

public class PetMemorialOwnerGump : Gump
{
    private PetMemorialInfo _info;

    public PetMemorialOwnerGump(PetMemorialInfo info) : base(100, 100)
    {
        _info = info;

        AddPage(0);
        AddBackground(0, 0, 320, 240, 5054);
        AddLabel(20, 20, 0, "Pet Memorial Customization");

        AddLabel(20, 50, 0, "Epitaph:");
        AddTextEntry(20, 70, 280, 20, 0, 0, _info.PetMemorialEpitaph);

        AddLabel(20, 100, 0, "Pose:");
        AddRadio(20, 120, 210, 211, _info.Pose == PetMemorialPose.Standing, 1);
        AddLabel(45, 120, 0, "Standing");
        AddRadio(20, 140, 210, 211, _info.Pose == PetMemorialPose.Sleeping, 2);
        AddLabel(45, 140, 0, "Sleeping");

        AddLabel(20, 170, 0, "Material:");
        AddRadio(20, 190, 210, 211, _info.Material == PetMemorialMaterial.OriginalHue, 3);
        AddLabel(45, 190, 0, "Original Hue");
        AddRadio(160, 190, 210, 211, _info.Material == PetMemorialMaterial.Marble, 4);
        AddLabel(185, 190, 0, "Marble");
        AddRadio(160, 210, 210, 211, _info.Material == PetMemorialMaterial.Granite, 5);
        AddLabel(185, 210, 0, "Granite");

        AddButton(120, 210, 247, 248, 1, GumpButtonType.Reply, 0); // OK
    }

    public override void OnResponse(Server.Network.NetState sender, RelayInfo info)
    {
        Mobile from = sender.Mobile;

        if (info.ButtonID == 1)
        {
            TextRelay entry = info.GetTextEntry(0);
            _info.PetMemorialEpitaph = entry != null ? entry.Text : "";            switch (info.Switches[0])
            {
                case 1: _info.Pose = PetMemorialPose.Standing; break;
                case 2: _info.Pose = PetMemorialPose.Sleeping; break;
            }

            switch (info.Switches[1])
            {
                case 3: _info.Material = PetMemorialMaterial.OriginalHue; break;
                case 4: _info.Material = PetMemorialMaterial.Marble; break;
                case 5: _info.Material = PetMemorialMaterial.Granite; break;
            }

            from.SendMessage("Your memorial has been updated.");
        }
    }
}
