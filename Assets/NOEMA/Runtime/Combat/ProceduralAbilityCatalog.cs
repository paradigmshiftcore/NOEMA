using System;
namespace NOEMA.Combat
{
    // Candidate-only definitions. No claim of combat handler support.
    internal sealed class ProceduralAbility
    {
        internal readonly string Id, Family, Label;
        internal readonly int UnitCost, UnitValue;
        internal readonly bool Mechanism;
        internal ModTrait Traits=>Id.StartsWith("field.")?ModTrait.Keystone|ModTrait.Rewrite|((Id=="field.recursive" || Id=="field.timed")?ModTrait.Reconstruct|ModTrait.Routing:ModTrait.None):Id.StartsWith("route.")?ModTrait.Routing|ModTrait.Reconstruct:Mechanism?ModTrait.Extension:ModTrait.Amplifier;
        internal ProceduralAbility(string id,string family,string label,int cost,int value,bool mechanism=false)
        {Id=id;Family=family;Label=label;UnitCost=cost;UnitValue=value;Mechanism=mechanism;}
    }
    internal static class ProceduralAbilityCatalog
    {
        static readonly ProceduralAbility[] Definitions={
            new ProceduralAbility("aegis.spawn","GENESIS","创生护体：生成临时防御协议，每回合一次",40,1,true),
            new ProceduralAbility("recovery.spawn","GENESIS","创生回收：生成临时紧急散热，每回合一次",40,1,true),
            new ProceduralAbility("strike.spawn","GENESIS","创生重击：生成临时重装打击，每回合一次",40,1,true),
            new ProceduralAbility("repair.spawn","GENESIS","创生重构：生成临时装甲重构，每回合一次",40,1,true),
            new ProceduralAbility("defense.spawn","GENESIS","创生防御：生成临时防御协议，每回合一次",40,1,true),
            new ProceduralAbility("impact.spawn","GENESIS","创生解析：生成临时冲击解析，每回合一次",40,1,true),
            new ProceduralAbility("strike.guard","BASTION","盾击：消耗最多100自身护盾，等量增加伤害",35,1,true),
            new ProceduralAbility("strike.future","CHRONOS","时序重击：下回合额外造成40伤害",35,1,true),
            new ProceduralAbility("strike.relay","NEXUS","共鸣重击：下一张其他AI即时攻击增伤30%",35,1,true),
            new ProceduralAbility("recovery.thermal","OVERDRIVE","热能回收：额外消耗最多20温度，每度造成2伤害",35,1,true),
            new ProceduralAbility("recursive.permanent","RECURSION","常驻递归：每回合首次普通飞剑释放保留一半飞剑",70,1,true),
            new ProceduralAbility("infinite.repeat","RECURSION","递归无限剑域：每生成2剑额外生成1剑",35,1,true),
            new ProceduralAbility("infinite.thermal","OVERDRIVE","超频无限剑域：额外升温12，每生成3剑额外生成2剑",40,1,true),
            new ProceduralAbility("infinite.energy","ECO","节能无限剑域：累计实际生成6剑返还1电量，每回合一次",40,1,true),
            new ProceduralAbility("infinite.discard","GLITCH","异常无限剑域：换手实际弃置卡牌每张生成1剑，最多3剑",35,1,true),
            new ProceduralAbility("infinite.guard","BASTION","守护无限剑域：建立领域并获得100自身护盾",35,1,true),
            new ProceduralAbility("infinite.future","CHRONOS","时序无限剑域：下回合额外生成3剑",40,1,true),
            new ProceduralAbility("infinite.relay","NEXUS","共鸣无限剑域：下一张其他AI即时攻击增伤30%",35,1,true),
            new ProceduralAbility("infinite.spawn","GENESIS","创生无限剑域：生成临时剑影生成，每回合一次",40,1,true),
            new ProceduralAbility("recursive.sustain","RECURSION","持续递归：未来2回合开始时重新激活递归",40,1,true),
            new ProceduralAbility("recursive.discard","GLITCH","异常递归：未来2回合换手弃置至少1张牌时生成2剑",40,1,true),
            new ProceduralAbility("repair.sustain","CHRONOS","持续重构：未来2回合开始时自身修复50",40,1,true),
            new ProceduralAbility("cooling.sustain","CHRONOS","持续散热：未来2回合开始时自身降温10",40,1,true),
            new ProceduralAbility("impact.sustain","RECURSION","循环解析：未来2回合开始时记录50冲击",40,1,true),
            new ProceduralAbility("aegis.counter","BASTION","反击护体：本回合护盾吸收伤害的50%反击",35,1,true),
            new ProceduralAbility("aegis.break","ECO","能源护体：本回合护盾被击破返还1电量",35,1,true),
            new ProceduralAbility("defense.counter","BASTION","反击防御：本回合护盾吸收伤害的50%反击",35,1,true),
            new ProceduralAbility("defense.break","ECO","能源防御：本回合护盾被击破返还1电量",35,1,true),
            new ProceduralAbility("defense.carry","CHRONOS","继承防御：下回合保留剩余护盾的一半",35,1,true),
            new ProceduralAbility("counter.guard","BASTION","守护反制：释放冲击后按实际消耗的冲击一半获得自身护盾",35,1,true),
            new ProceduralAbility("counter.energy","ECO","能源反制：实际消耗至少100冲击返还1电量，每回合一次",35,1,true),
            new ProceduralAbility("counter.relay","NEXUS","协同反制：下一张其他AI即时攻击增伤30%",35,1,true),
            new ProceduralAbility("repair.retain","RECURSION","循环重构：修复后返还25冲击",30,1,true),
            new ProceduralAbility("repair.guard","BASTION","装甲重构：溢出修复转化为目标护盾",35,1,true),
            new ProceduralAbility("repair.future","CHRONOS","时序重构：下回合出牌者额外恢复50完整度",35,1,true),
            new ProceduralAbility("cooling.guard","BASTION","守护散热：每实际降低1度温度获得5自身护盾",35,1,true),
            new ProceduralAbility("cooling.relay","NEXUS","协同散热：下一张任意AI指令温升降低8",25,1,true),
            new ProceduralAbility("recovery.retain","RECURSION","循环回收：返还1把消耗的飞剑",25,1,true),
            new ProceduralAbility("recovery.guard","BASTION","护盾回收：额外获得100自身护盾",30,1,true),
            new ProceduralAbility("recovery.energy","ECO","能源回收：返还1电量，每回合一次",35,1,true),
            new ProceduralAbility("recovery.relay","NEXUS","散热接力：下一张任意AI指令温升降低8",25,1,true),
            new ProceduralAbility("defense.future","CHRONOS","时序防御：下回合出牌者获得100护盾",35,1,true),
            new ProceduralAbility("impact.future","CHRONOS","时序冲击：下回合额外记录100冲击",35,1,true),
            new ProceduralAbility("impact.guard","BASTION","守护解析：每实际记录1冲击获得1自身护盾",35,1,true),
            new ProceduralAbility("release.spawn","GENESIS","创生归一：释放后生成一张临时剑影生成，每回合一次",40,1,true),
            new ProceduralAbility("recursive.guard","BASTION","守护递归：启动递归时获得100自身护盾",35,1,true),
            new ProceduralAbility("recursive.future","CHRONOS","时序递归：下回合额外生成2剑",35,1,true),
            new ProceduralAbility("recursive.relay","NEXUS","协同递归：下一张其他AI即时攻击增伤30%，每回合一次",35,1,true),
            new ProceduralAbility("aegis.refund","RECURSION","循环护体：消耗3剑后返还1剑",30,1,true),
            new ProceduralAbility("aegis.future","CHRONOS","时序护体：下回合为出牌者获得100护盾",35,1,true),
            new ProceduralAbility("generation.future","CHRONOS","未来剑影：下回合额外生成3剑",40,1,true),
            new ProceduralAbility("release.thermal","OVERDRIVE","超频归一：额外消耗最多30温度，每度增加2伤害",40,1,true),
            new ProceduralAbility("release.inverse","GLITCH","逆向归一：改为按缺少的飞剑数量每剑造成35伤害，不消耗飞剑",40,1,true),
            new ProceduralAbility("release.relay","NEXUS","共鸣归一：下一张其他AI即时攻击增伤30%，每回合一次",35,1,true),
            new ProceduralAbility("generation.repeat","RECURSION","递归剑影：额外生成1把飞剑",25,1,true),
            new ProceduralAbility("generation.thermal","OVERDRIVE","过载剑影：额外生成3把飞剑，额外升温12",35,1,true),
            new ProceduralAbility("generation.guard","BASTION","守护剑影：每实际生成1把飞剑获得25自身护盾",35,1,true),
            new ProceduralAbility("generation.energy","ECO","能源剑影：实际生成至少3把飞剑返还1电量",40,1,true),
            new ProceduralAbility("field.energy","ECO","节能剑域：每回合1剑，每实际生成3剑返还1电量",40,1,true),
            new ProceduralAbility("field.timed","CHRONOS","时序剑域：移除唯一，回溯，持续2回合，可刷新",70,1,true),
            new ProceduralAbility("field.discard","GLITCH","异常剑域：换手弃置原生指令时每张生成1剑，最多5剑",40,1,true),
            new ProceduralAbility("field.ally","NEXUS","共鸣剑域：其他AI每次成功出牌生成1剑，每回合最多4剑",40,1,true),
            new ProceduralAbility("field.spawn","GENESIS","创生剑域：每回合生成一张临时原生剑影生成",45,1,true),
            new ProceduralAbility("field.recursive","RECURSION","递归剑域：移除唯一，回流，最多3层",75,1,true),
            new ProceduralAbility("field.thermal","OVERDRIVE","超频剑域：每回合4剑，升温12",40,1,true),
            new ProceduralAbility("field.guard","BASTION","守护剑域：溢出飞剑转35护盾",35,1,true),
            new ProceduralAbility("route.retain","GLITCH","保留：回合结束留在手牌",15,1,true),
            new ProceduralAbility("route.top","CHRONOS","回溯：使用后返回抽牌区顶部",35,1,true),
            new ProceduralAbility("damage.percent","OVERDRIVE","伤害增幅",10,10),
            new ProceduralAbility("heat.reduce","ECO","温升降低",8,2),
            new ProceduralAbility("shield.percent","BASTION","护盾增幅",10,10),
            new ProceduralAbility("resource.extra","GENESIS","原生资源增幅",12,1),
            new ProceduralAbility("relay.attack","NEXUS","协同增幅：下一张其他AI的即时攻击指令伤害提高30%，每回合一次",35,1,true),
            new ProceduralAbility("relay.cool","NEXUS","热能接力：下一张任意AI指令温升降低8，每回合一次",25,1,true),
            new ProceduralAbility("swap.guard","NEXUS","交接协议：使用防御协议后，下一名其他AI出牌时获得80护盾，每回合一次",30,1,true),
            new ProceduralAbility("blade.spawn","GENESIS","指令衍生：使用剑影生成后生成一张临时原生剑影生成，每回合一次",40,1,true),
            new ProceduralAbility("blade.delay","CHRONOS","未来剑域：消耗全部飞剑，下回合造成每剑45伤害",40,1,true),
            new ProceduralAbility("heat.strike","OVERDRIVE","热能打击：重装打击额外消耗最多40温度，每度增加2伤害",35,1,true),
            new ProceduralAbility("blade.discard","GLITCH","弃剑协议：回合换手弃置此牌时生成2剑，每回合一次",30,1,true),
            new ProceduralAbility("blade.shield","BASTION","剑盾转换：消耗全部飞剑，每剑生成30自身护盾，替代攻击",40,1,true),
            new ProceduralAbility("blade.recovery","ECO","剑能回收：每消耗4剑返还1电量",35,1,true),
            new ProceduralAbility("impact.retain","BASTION","冲击循环：反制后保留一半冲击",40,1,true),
            new ProceduralAbility("blade.retain","RECURSION","剑阵保留：释放后保留一半飞剑",40,1,true),
            new ProceduralAbility("shield.impact","BASTION","冲击壁垒：生成护盾时记录50冲击",35,1,true),
            new ProceduralAbility("repeat.partial","RECURSION","部分追加执行",40,1,true),
            new ProceduralAbility("delay.execute","CHRONOS","延迟执行",25,1,true),
            new ProceduralAbility("copy.native","GLITCH","原生镜像",45,1,true),
            new ProceduralAbility("ally.feedback","NEXUS","队友反馈",25,1,true),
            new ProceduralAbility("energy.refund","ECO","能源返还",35,1,true)
        };
        internal static ProceduralAbility[] All()=> (ProceduralAbility[])Definitions.Clone();
        internal static ProceduralAbility Find(string id)=>Array.Find(Definitions,d=>d.Id==id);
        internal static int Value(ProceduralAbility d,int tier)=>d.Mechanism?d.UnitValue:Math.Max(1,(d.UnitValue*tier+4)/5);
        internal static int Cost(ProceduralAbility d,int tier)=>d.Mechanism?d.UnitCost:Math.Max(1,(d.UnitCost*tier+4)/5);
    }
}
