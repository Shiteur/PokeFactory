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

        if(!string.IsNullOrEmpty(set.HeldItemName))
        pokemon.SetItem(ItemDatabase.Get(set.HeldItemName));

        pokemon.SetNature(NatureDatabase.Get(set.NatureName));
        pokemon.SetIVs(set.IVs);
        pokemon.SetEVs(set.EVs);
        pokemon.SetAbility(AbilityDatabase.Get(set.AbilityName));
        pokemon.SetGender(set.Gender);

        foreach(string move in set.MovesName) pokemon.LearnMove(MoveDatabase.Get(move));

        pokemon.CalculateStats(); //We change the EVs and IVs
        pokemon.HealFull();

        return pokemon;
    }
}