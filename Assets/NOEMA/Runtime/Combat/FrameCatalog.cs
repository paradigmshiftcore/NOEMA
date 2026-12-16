using System;
using System.Linq;

namespace NOEMA.Combat
{
    internal enum NativeMechanism { Swords, Impact, Prediction, Memory, Infection, Thermal }
    internal sealed class FrameIdentity
    {
        internal readonly string Id, Name;
        internal readonly NativeMechanism Mechanism;
        internal readonly bool DemoPlayable;
        internal FrameIdentity(string id,string name,NativeMechanism mechanism,bool playable)
        { Id=id; Name=name; Mechanism=mechanism; DemoPlayable=playable; }
    }

    // GDD v0.16 chapter 16 identities; no unapproved combat balance values.
    internal static class FrameCatalog
    {
        static readonly FrameIdentity[] entries={
            new FrameIdentity("REI-07","白夜",NativeMechanism.Swords,true),
            new FrameIdentity("AEGIS-01","艾吉斯",NativeMechanism.Impact,true),
            new FrameIdentity("NYX-02","妮克斯",NativeMechanism.Prediction,false),
            new FrameIdentity("ECHO-03","艾可",NativeMechanism.Memory,false),
            new FrameIdentity("IRIS-09","伊莉丝",NativeMechanism.Infection,false),
            new FrameIdentity("VERA-05","薇拉",NativeMechanism.Thermal,false)
        };
        internal static FrameIdentity[] All()=>entries.ToArray();
        internal static FrameIdentity Find(string id)=>entries.FirstOrDefault(e=>e.Id==id);
    }
}
