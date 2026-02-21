
using Server.Gumps;

public class PetMemorialPlaqueGump : Gump
{
    public PetMemorialPlaqueGump(PetMemorialInfo info) : base(100, 100)
    {
        AddPage(0);
        AddBackground(0, 0, 300, 200, 5054);
        AddLabel(20, 20, 0, string.Format("{0}'s Memorial", info.PetName));
        AddLabel(20, 40, 0, string.Format("Owner: {0}", info.OwnerName));
        AddLabel(20, 60, 0, string.Format("Date: {0}", info.MemorializedOn.ToShortDateString()));
        AddLabel(20, 80, 0, "Epitaph:");
        AddHtml(20, 100, 260, 60, string.Format("<i>{0}</i>", info.PetMemorialEpitaph), false, false);
    }
}