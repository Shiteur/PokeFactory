namespace PokemonGame.BattleModule;
class Battle
{
    BattleField field;
    List<BattleAction> actionsQueue;

    public Battle(BattleField field, List<BattleAction> actionsQueue)
    {
        this.field= field;
        this.actionsQueue= actionsQueue;
    }
}