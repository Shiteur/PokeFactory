namespace PokemonGame.MoveModule;
enum MoveTarget{
    adjacent_pokemon,
    adjacent_foe,
    adjacent_all_foe,
    all_foe,
    adjacent_all_pokemon,
    all_pokemon,
    user,
    user_or_adjacent_ally,
    adjacent_ally,
    all_ally,
    all_ally_but_user,
    any_other_pokemon,
    random_foe
}