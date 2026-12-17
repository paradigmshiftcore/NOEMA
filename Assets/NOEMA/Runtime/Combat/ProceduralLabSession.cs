namespace NOEMA.Combat
{
    // In-memory sandbox only. Production access and durable atomic save are separate.
    internal sealed class ProceduralLabSession
    {
        ProceduralModInstance current;
        ProceduralRewrite pending;
        int data;
        internal int Data=>data;
        internal ProceduralModInstance Current=>current.Copy();
        internal ProceduralModInstance Candidate=>pending?.candidate.Copy();
        internal ProceduralLabSession(ProceduralModInstance source,int initialData)
        {
            if(ProceduralModValidator.Validate(source)!="" || initialData<0 || string.IsNullOrEmpty(source.ownerId))
                throw new System.ArgumentException("Invalid lab source");
            current=source.Copy();data=initialData;
        }
        internal bool BeginRewrite(int index)
        {
            if(pending!=null)return false;
            var next=ProceduralRewrite.Begin(current,index,current.ownerId,data);
            if(next==null)return false;
            pending=next;current=next.original.Copy();data=next.remainingData;return true;
        }
        internal bool Resolve(bool accept)
        {
            if(pending==null)return false;
            var result=pending.Resolve(accept);
            if(result==null)return false;
            current=result;pending=null;return true;
        }
        internal bool Upgrade()
        {
            if(pending!=null)return false;
            var next=ProceduralGrowth.Upgrade(current,data,out int cost);
            if(next==null)return false;
            current=next;data-=cost;return true;
        }
    }
}
