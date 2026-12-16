using System;
using System.Collections.Generic;
using NOEMA.Core;

namespace NOEMA.Dive
{
    /// <summary>深潜节点种类。</summary>
    public enum Kind { Conflict, Risk, Event, Repair, Rebuild, Boss }
    /// <summary>单局状态。</summary>
    public enum Phase { Map, Inside, Victory, Defeat }

    /// <summary>只读路线节点，使用稳定标识连接下一层。</summary>
    public sealed class NodeDefinition
    {
        public string Id { get; }
        public Kind Type { get; }
        public IReadOnlyList<string> Next { get; }

        internal NodeDefinition(string id, Kind type, params string[] next)
        {
            Id = id;
            Type = type;
            Next = Array.AsReadOnly(next);
        }
    }

    /// <summary>测试意识域，固定路线覆盖两种休息节点，分支路线按种子生成。</summary>
    public sealed class DomainDefinition
    {
        public const string Id = "test.depth01";
        public IReadOnlyList<NodeDefinition> Nodes { get; }
        public uint Seed { get; }
        public bool Branching { get; }

        /// <summary>生成从入口到首领的有向无环地图。</summary>
        public DomainDefinition(uint seed, bool branching)
        {
            Seed = seed;
            Branching = branching;
            var rng = new SeedStream(seed);
            var nodes = new List<NodeDefinition>();
            var route = new[]{Kind.Conflict, Kind.Event, Kind.Repair, Kind.Risk, Kind.Rebuild, Kind.Conflict, Kind.Boss};
            for (int i=0; i<route.Length; i++)
            {
                bool split = branching && (i==1 || i==3 || i==5);
                bool forks = branching && (i==0 || i==2 || i==4);
                string[] next = i==6 ? Array.Empty<string>() : forks ?
                    new[]{ $"{i+1}a", $"{i+1}b" } : new[]{ $"{i+1}a" };
                Kind first = route[i];
                if (split)
                {
                    var other = (Kind)(((int)first + 1 + rng.Next(2)) % 3);
                    if (rng.Next(2)==1) (first,other) = (other,first);
                    nodes.Add(new NodeDefinition($"{i}b",other,next));
                }
                nodes.Add(new NodeDefinition($"{i}a",first,next));
            }
            Nodes = nodes.AsReadOnly();
        }

        /// <summary>按标识查询节点。</summary>
        public NodeDefinition Find(string id)
        {
            foreach (var node in Nodes) if (node.Id==id) return node;
            return null;
        }
    }

    /// <summary>单次深潜状态，由深潜会话提交节点结果。</summary>
    public sealed class RunState
    {
        readonly List<string> cleared = new List<string>();
        public Guid RunId { get; }
        public string Frame { get; }
        public DomainDefinition Domain { get; }
        public Phase Status { get; private set; }
        public NodeDefinition Current { get; private set; }
        public IReadOnlyList<string> Cleared => cleared.AsReadOnly();

        /// <summary>从测试出战名单中选择一台机体。</summary>
        public RunState(DomainDefinition domain, string frame, Guid? runId = null)
        {
            Domain = domain ?? throw new ArgumentNullException(nameof(domain));
            if (frame!="REI-07" && frame!="AEGIS-01") throw new ArgumentException(nameof(frame));
            Frame = frame;
            RunId = runId ?? Guid.NewGuid();
        }

        /// <summary>只允许从地图进入相邻节点。</summary>
        public bool CanEnter(string id)
        {
            if (Status!=Phase.Map) return false;
            if (Current==null) return id=="0a";
            foreach (var next in Current.Next) if (id==next) return true;
            return false;
        }

        /// <summary>拒绝跳层和重复进入。</summary>
        public bool Enter(string id)
        {
            if (!CanEnter(id)) return false;
            Current = Domain.Find(id);
            Status = Phase.Inside;
            return true;
        }

        /// <summary>仅结算当前节点一次。</summary>
        public bool Resolve(string id, bool success)
        {
            if (Status!=Phase.Inside || Current.Id!=id) return false;
            if (success) cleared.Add(id);
            Status = !success ? Phase.Defeat : Current.Type==Kind.Boss ? Phase.Victory : Phase.Map;
            return true;
        }
    }
}

