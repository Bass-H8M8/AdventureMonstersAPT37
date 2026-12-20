using Dawnsbury.Core.Mechanics.Treasure;
using Dawnsbury.Modding;

namespace Dawnsbury.Mods.APT37.AdventureMonstersAPT37;

public class LoadMod
{
    [DawnsburyDaysModMainMethod]

    public static void BootMod()
    {
        AddMonsters.LoadMonsters();
     
    }
}