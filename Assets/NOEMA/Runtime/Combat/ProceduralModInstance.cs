using System;
namespace NOEMA.Combat
{
    // Serialization boundary: final rolled values, not just a seed.
    [Serializable] internal sealed class ProceduralAffix
    {
        public string abilityId;
        public int tier, value;
        public bool added, extension;
        internal ProceduralAffix Copy()=> (ProceduralAffix)MemberwiseClone();
    }
    [Serializable] internal sealed class ProceduralModInstance
    {
        public int version=1;
        public string id, ownerId, familyId, coreId;
        public uint seed;
        public ModRarity rarity;
        public int level, maturity, budget, gb, watts, attempts;
        public ProceduralAffix[] affixes=Array.Empty<ProceduralAffix>();
        internal ProceduralModInstance Copy()
        {
            var copy=(ProceduralModInstance)MemberwiseClone();
            copy.affixes=Array.ConvertAll(affixes,a=>a.Copy());
            return copy;
        }
    }
}
