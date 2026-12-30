using System.Collections.Generic;
using Quintessential;
using Quintessential.Components;

namespace TestMod;

public class XenophillicComponent : IBondComponent {
    Bond self;
    Molecule m;

    public Identifier Id => TestMod.Instance.GetIdentifier("xenophilic_component");
    public CycleEvent.CycleEventExecutionType CallbackType => CycleEvent.CycleEventExecutionType.AfterLateGlyphs;

    public void OnBind(Bond self, Molecule m) {
        this.self = self;
        this.m = m;
    }

    public void OnUnbind(Bond self, Molecule m) {
        this.self = null;
        this.m = null;
    }

    public void OnRemoveFromMolecule(Molecule m) => self.RemoveComponent(Id);


    public void OnAddToMolecule(Molecule m) {
        this.m = m;
        Atom side1 = m.GetAtoms()[self.hexPos1];
        Atom side2 = m.GetAtoms()[self.hexPos2];
        if(side1 == null || side2 == null) {
            return;
        }
        if(side1.atomType.Equals(side2.atomType)) {
            m.RemoveBond(self.hexPos1, self.hexPos2);
        }
    }

    public void OnCycleCallback(Sim s, CycleEvent.CycleEventExecutionType exType) {
        Maybe<AtomReference> side1 = s.FindAtom(self.hexPos1);
        Maybe<AtomReference> side2 = s.FindAtom(self.hexPos2);
        if(!(side1.HasValue() && side2.HasValue())) {
            return;
        }
        
        if(side1.GetValue().atomType.Equals(side2.GetValue().atomType)){
            s.GetMoleculeAt(self.hexPos1).GetValue().RemoveBond(self.hexPos1, self.hexPos2);
        }
    }

    public void OnClone(ref Bond cloned) {}

    public static void register() {
        QApi.AddComponentToBond([TestMod.Instance.GetIdentifier("xenophillic")], bond => new XenophillicComponent());
    }
}