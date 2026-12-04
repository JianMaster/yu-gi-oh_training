using System.Collections.Generic;

public class Effect {
    public int SpellSpeed { get; set; }
    public List<IEffectAction> Actions { get; set; } = new();
}