using PKForge.Engine.Roms;

namespace PKForge.Engine.Tests;

/// <summary>Recognizing the real ROMs in PKFORGE_ROM_DIR by their contents, so a renamed file
/// (the player names a ROM after the save it should pair with) is still tested.</summary>
internal static class RealRoms
{
    /// <summary>Super Mariomon's ROM, whatever its file is called: its header title ("MARIOMON 1.5").</summary>
    public static bool IsMariomon(byte[] rom) =>
        RomIdentity.HeaderTitle(rom)?.StartsWith("MARIOMON", StringComparison.OrdinalIgnoreCase) == true;
}
