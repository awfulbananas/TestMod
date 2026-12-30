using Quintessential;

namespace TestMod;

public class XenophillicBond {
    public static BondType addBond() {
        BondTexture xenophilcTextures = new BondTexture {
            texture = AssetLoaderHelper.LoadTexture("textures/test_mod_awfulbananas/bonds/xenophillic"),
            textureOffset = new Vector2(1, 0),
            normalMap = AssetLoaderHelper.LoadTexture("textures/test_mod_awfulbananas/bonds/xenophillic_normals"),
            bondAnim = BondTextures.standard.bondAnim,
            glyphAnim = BondTextures.standard.glyphAnim,
            bondSound = BondTextures.standard.bondSound
        };

        BondType xenophilicBond = new BondType(
            TestMod.Instance.GetIdentifier("xenophillic"),
            xenophilcTextures,
            BondTypes.GetBondType("om:standard").unbondAnim,
            [],
            0,
            BondOverlapMode.OnlyListed
        );
        TestMod.Instance.AddBondType(xenophilicBond, true);
        XenophillicComponent.register();
        return xenophilicBond;
    }

    
    
}