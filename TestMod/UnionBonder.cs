using Quintessential;

namespace TestMod;

public class UnionBonder {
    public static Texture unionBase = AssetLoaderHelper.LoadTexture("textures/test_mod_awfulbananas/parts/bonder_base");
    public static Texture unionBowl = AssetLoaderHelper.LoadTexture("textures/test_mod_awfulbananas/parts/bonder_ring");
    public static Texture unionBond = AssetLoaderHelper.LoadTexture("textures/test_mod_awfulbananas/parts/bonder_bond");
    public static Texture unionCylinder = AssetLoaderHelper.LoadTexture("textures/test_mod_awfulbananas/parts/bond_cylinder_pattern");
    public static Texture unionCylinderLight = AssetLoaderHelper.LoadTexture("textures/test_mod_awfulbananas/parts/bond_cylinder_lightmap");

    public static void addPart(BondType bondType) {
        BonderInfo unionBonderInfo = new BonderInfo([bondType], false, new HexIndex(0,0), new HexIndex(1, 0));
        PartType unionBonder = new() {
            cost = 20,
            isFullHexCover = true,
            glowTexture = Assets.textures.select.double_glow,
            strokeTexture = Assets.textures.select.double_stroke,
            //iconTexture = Assets.textures.parts.icons.bonder,
            //iconHoverTexture = Assets.textures.parts.icons.bonder_hover,
            glyphHexes = [new HexIndex(0,0), new HexIndex(1, 0)],
            bonders = [unionBonderInfo],
            Id = TestMod.Instance.GetIdentifier("union_bonder"),
            permissionCategory = PuzzlePermissions.None,
            CustomPermissionCheck =
                perms => perms.Contains(TestMod.Instance.GetIdentifier("union_bonder"))
        };
        QApi.AddPartType(TestMod.Instance, unionBonder, "union_bonder", renderGlyph);
        QApi.AddPartTypeToPanel(unionBonder, false);
        TestMod.Instance.AddPuzzlePermission("union_bonder");
        TestMod.Instance.AddRecipe(new(), unionBonder.Id, unionBonder.Id);
    }

    public static void renderGlyph(Part part, Vector2 position, SolutionEditorBase editor, PartRenderer renderer) {
        float hexWidth = 82f;
        float hexHeight = 96f;
        renderer.RenderBase(unionBase, Vector2.Zero, new Vector2(hexWidth / 2, hexHeight / 2), 0f);
        foreach (HexIndex bowl in part.GetType().glyphHexes) {
            renderer.RenderRotating(unionBowl, bowl, Vector2.Zero);
        }
        float bondWidth = 26f;
        float bondHeight = 44f;
        renderer.RenderOnHexEdge(unionBond, new HexIndex(1, 0), Vector2.Zero, new Vector2((bondWidth + hexWidth)/2, (hexHeight - bondHeight)/2 - 5), 0f);
        renderer.RenderBonderCylinder(unionCylinderLight, unionCylinder, new HexIndex(0,0), 0f);
    }
}