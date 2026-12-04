public class EffectContext {
    public Player activater;
    public Player opponent;
    public CardBase srcCard;
    public CardBase targetCard;
    public Zone zone;
    public DuelAction duelAction;

    public EffectContext(ActionContext ctx, DuelAction da) {
        activater = ctx.player;
        opponent = ctx.opponent;
        srcCard = ctx.selectedCard;
        targetCard = ctx.targetCard;
        zone = ctx.toZone ?? srcCard.Zone;
        duelAction = da;
    }
}