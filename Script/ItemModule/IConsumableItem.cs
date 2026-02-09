namespace PokemonGame.ItemModule;
interface IConsumableItem : IHeldItem
{
    bool Consumed {get;}
}