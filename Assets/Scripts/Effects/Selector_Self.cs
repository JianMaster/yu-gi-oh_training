public class Selector_Self : IPlayerSelector {
    public Player Select(ActionContext ctx) {
        return ctx.player;
    }
}