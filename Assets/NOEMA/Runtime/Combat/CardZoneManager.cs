using System.Collections.Generic;
namespace NOEMA.Combat
{
    internal sealed class CardZoneManager
    {
        readonly HashSet<int> used=new HashSet<int>();
        readonly List<Card> priority=new List<Card>();
        internal bool CanUse(Card card)=>!card.Properties.Has(InstructionTrait.Unique)||!used.Contains(card.Id);
        internal void CopyFrom(CardZoneManager source){used.UnionWith(source.used);priority.AddRange(source.priority);}
        internal void Route(Pilot pilot,Card card)
        {
            if(card.Properties.Has(InstructionTrait.Unique))used.Add(card.Id);
            if(card.Temporary || card.Properties.Has(InstructionTrait.Transient))return;
            switch(card.Properties.Destination)
            {
                case CardDestination.Discard:pilot.Discard.Add(card);break;
                case CardDestination.Exhaust:pilot.Exhaust.Add(card);break;
                case CardDestination.DrawPool:pilot.Draw.Add(card);break;
                case CardDestination.DrawTop:pilot.Draw.Insert(0,card);priority.Insert(0,card);break;
                case CardDestination.Removed:break;
            }
        }
        internal int PriorityIndex(List<Card> draw)
        {
            while(priority.Count>0)
            {
                var card=priority[0];priority.RemoveAt(0);
                int index=draw.IndexOf(card);if(index>=0)return index;
            }
            return -1;
        }
    }
}
