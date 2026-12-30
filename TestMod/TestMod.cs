using Quintessential;

namespace TestMod;

internal class TestMod : QuintessentialMod, IDataMod {
    public static TestMod Instance { get; }
    public override string ModId => "test_mod_awfulbananas";

    public override void Load() {
        TestMod.Instance.Log.Log(Quintessential.Logging.LogLevel.Info, "Test Mod Loaded");
    }

    public override void LoadContent() {
        AtomType testAtom = new() {
            shadow = Assets.textures.atoms.elements.fire_shadow,
            symbol = Assets.textures.atoms.elements.quintessence_symbol,
            isGlassy = true,
            glassyTextures = new() {
                base1 = Assets.textures.atoms.elements.fire_base,
                base2 = Assets.textures.transparent,
                fog = Assets.textures.atoms.elements.air_fog,
            }
        };
        TestMod.Instance.AddAtomType(testAtom, "test_atom");
        
        BondType xenophillicBond = XenophillicBond.addBond();
        UnionBonder.addPart(xenophillicBond);
    }

    public override void LoadCompatContent() { }
    public override void FinaliseContent() { }

    public override void PostLoad() { }
	public override void Unload() { }
}
