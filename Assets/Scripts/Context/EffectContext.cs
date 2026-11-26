public struct EffectContext {
    public Player activater;
    public Player opponent;
    public Zone zone;
    public DuelAction duelAction;

    public EffectContext(ActionContext ctx, DuelAction da) {
        activater = ctx.player;
        opponent = ctx.opponent;
        zone = ctx.toZone;
        duelAction = da;
    }
}