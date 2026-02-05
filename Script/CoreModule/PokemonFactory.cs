using PokemonGame.DataModule;
using PokemonGame.MoveModule;

namespace PokemonGame.CoreModule;
static class PokemonFactory
{
    public static Pokemon CreateFromSet(PokemonSet set)
    {
        Pokemon pokemon = new Pokemon(set.Species, set.Level);

        if(!string.IsNullOrEmpty(set.NicknamePoke))
        pokemon.SetNickName(set.NicknamePoke);

        if(set.HeldItem !=null)
        pokemon.SetItem(set.HeldItem);

        pokemon.SetNature(NatureDatabase.Get(set.NatureName));
        pokemon.SetIVs(set.IVs);
        pokemon.SetEVs(set.EVs);
        pokemon.SetAbility(AbilityDatabase.Get(set.AbilityName));

        foreach(string move in set.MovesName) pokemon.LearnMove(MoveDatabase.Get(move));

        pokemon.CalculateStats(); //We change the EVs and IVs
        pokemon.HealFull();

        return pokemon;
    }
}