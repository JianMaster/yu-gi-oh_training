public class Selector_Opponent : IPlayerSelector {
    public Player Select(ActionContext ctx) {
        return ctx.opponent;
    }
}