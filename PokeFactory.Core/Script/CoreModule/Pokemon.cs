using PokemonGame.DataModule;
using PokemonGame.StatsModule;
using PokemonGame.AbilityModule;
using PokemonGame.StatusModule;
using PokemonGame.MoveModule;
using PokemonGame.ItemModule;
using PokemonGame.BattleModule;

namespace PokemonGame.CoreModule;
class Pokemon{
    public PokemonSpecies Species {get;}
    public string Nickname {get; set;}

    public int Level {get; private set;}

    public Nature Nature {get; set;}
    public bool Gender {get;set;}//false for female and true for male.

    // Stats
    public int MaxPv {get; private set;}
    public int Pv {get; private set;}
    public int Attack {get;  private set;}
    public int Defense {get; private set;}
    public int SpeAttack {get; private set;}
    public int SpeDefense {get; private set;}
    public int Speed {get; private set;}
    public StatBlock IVs {get; set;}
    public StatBlock EVs {get; set;}

    public BattleStats BattleStats {get;}
    public StatusPrototype? CurrentStatus {get; private set;}
    public List<IVolatileStatus> VolatileStatuses {get;} = new();

    public IHeldItem? HeldItem{get; set;}

    // Abilities
    public Ability CurrentAbility {get; set;}

    public List<Move> Moves {get; private set;}

    // Battle info
    public Move? SelectMove {get; set;}

    // Constructeur
    public Pokemon(PokemonSpecies species, int level){
        Species = species;
        Nickname = species.Name;
        Level = level;
        Nature = NatureDatabase.GetRondomNature();
        Gender = Random.Shared.Next(1000) < species.MaleRate;

        IVs = StatGenerator.RandomIVs();
        EVs = StatGenerator.EmptyEVs(); // All EVs start at 0
        BattleStats = new BattleStats();
        CalculateStats();
        Pv = MaxPv;

        CurrentAbility = TakeAbility();
        CurrentStatus = null;
        VolatileStatuses = new List<IVolatileStatus>();

        Moves = new List<Move>();
        HeldItem = null;

        SelectMove=null;
    }

    public void RenamePokemon(string newName) => Nickname = newName;

    public void CalculateStats()
    {
        MaxPv = ((IVs.HP + 2* Species.BaseMaxPv + (EVs.HP/4))* Level/100 )+ Level +10;
        Attack = (int)Math.Floor((((IVs.Attack + 2* Species.BaseAttack + (EVs.Attack/4)) * Level/100)+5)* Nature.GetStatModifier(StatsModule.StatNatureType.Attack));
        Defense = (int)Math.Floor((((IVs.Defense + 2* Species.BaseDefense + (EVs.Defense/4)) * Level/100)+5)* Nature.GetStatModifier(StatsModule.StatNatureType.Defense));
        SpeAttack = (int)Math.Floor((((IVs.SpecialAttack + 2* Species.BaseSpeAttack + (EVs.SpecialAttack/4)) * Level/100)+5)* Nature.GetStatModifier(StatsModule.StatNatureType.SpeAttack));
        SpeDefense = (int)Math.Floor((((IVs.SpecialDefense + 2* Species.BaseSpeDefense + (EVs.SpecialDefense/4)) * Level/100)+5)* Nature.GetStatModifier(StatsModule.StatNatureType.SpeDefense));
        Speed = (int)Math.Floor((((IVs.Speed + 2* Species.BaseSpeed + (EVs.Speed/4)) * Level/100)+5)* Nature.GetStatModifier(StatsModule.StatNatureType.Speed));
    }

    private Ability TakeAbility(){
        // Choose an ability from the list
        if(Species.PossibleAbilities.Count == 0) throw new Exception ($"{Nickname} doesen't have any abilities!"); 

        return Species.PossibleAbilities[0]; // For simplicity, just take the first ability
    }
    public void SetGender(bool gender) => Gender=gender;
    public void SetNickName(string name) => Nickname = name;
    public void SetNature(Nature nature) => Nature = nature;
    public void SetIVs(StatBlock ivs) => IVs = ivs;
    public void SetEVs(StatBlock evs) => EVs = evs;
    public void SetAbility(Ability ability)
    {
        //chek if ability is in PossibleAbillities
        if(!Species.PossibleAbilities.Any(a => a.Name == ability.Name)) throw new Exception($"{Species.Name} can't have the ability {ability}");
        CurrentAbility=ability;
    }
    public void SetItem(IHeldItem item) => HeldItem = item;

    public bool IsFlying() => Species.Type1 == PokemonType.Flying || Species.Type2 == PokemonType.Flying || CurrentAbility.Name == "Levitate";
    public bool IsToxicSpikesImmun() => Species.Type1 == PokemonType.Steel || Species.Type2 == PokemonType.Steel || Species.Type1 == PokemonType.Flying || Species.Type2 == PokemonType.Flying || CurrentAbility.Name == "Levitate";
    
    public void AddVolatileStatus(IVolatileStatus status, Pokemon? source,BattleField field)
    {
        status.OnApply(this, source);
        if(canAddVolatileStatus(status, field)) VolatileStatuses.Add(status);
        else Journal.Log($"{Nickname} is already be affected by {status}");
        HeldItem?.OnAddVolatileStatus(this,status);
    }

    private bool canAddVolatileStatus(IVolatileStatus status, BattleField field)
    {
        if(field.CurrentTerrain?.PreventVolatileStatus(this, status) == true)
        {
            Journal.Log("The terrain prevents confusion!");
            return false;
        }
        foreach (var v in VolatileStatuses)
        {
            if (v.Name == status.Name) return false;//don't stack the same voltile status
        }
        return true;
    }

    public bool TryApplyStatus(StatusPrototype newStatus,BattleField field, bool force = false, Pokemon? source = null)
    {
        if(CurrentAbility?.PreventStatus(newStatus) == true) return false;
        if(field.CurrentTerrain?.PreventStatus(this, newStatus) == true)
        {
            Journal.Log($"The {field.CurrentTerrain.Name} prevents {newStatus.Name}!");
            return false;
        }
        if(field.CurrentWeather?.PreventStatus(newStatus) == true)
        {
            Journal.Log($"The {field.CurrentWeather.Name} prevents {newStatus.Name}!");
            return false;
        }

        if (CurrentStatus != null)
        {
            if (!force && !newStatus.CanReplace(CurrentStatus))
            {
                Journal.Log($"{Nickname} is already affected by {CurrentStatus.Name} and cannot be affected by {newStatus.Name}.");
                return false;
            }
            CurrentStatus.OnRemove(this);
        }
        CurrentStatus = newStatus;
        CurrentStatus.OnApply(this);
        CurrentAbility?.OnStatusApplied(this, newStatus, source,field);

        Journal.Log($"{Nickname} is now affected by {newStatus.Name}.");
        BattleEvents.RaiseStateChanged();
        HeldItem?.OnTryApplyStatus(this);
        return true;
    }

    public bool CanAct()
    {
        foreach (var v in VolatileStatuses)
        {
            if (!v.OnBeforeMove(this)) return false;
        }

        if(CurrentStatus == null) return true;
        return CurrentStatus.CanAct(this);
    }
    public void CureStatus()
    {
        if(CurrentStatus == null) return;
        CurrentStatus.OnRemove(this);
        Journal.Log($"{Nickname} is cured of {CurrentStatus.Name}.");
        CurrentStatus = null;
        BattleEvents.RaiseStateChanged();
    }
    public void OnTurnStart()
    {
        CurrentAbility.OnTurnStart(this);
        CurrentStatus?.OnTurnStart(this);
        if(CurrentStatus?.IsFinished == true) CureStatus();
    }
    public void OnTurnEnd(BattleField field)
    {
        HeldItem?.OnTurnEnd(this);
        foreach (var v in VolatileStatuses.ToList())
        {
            v.OnTurnEnd(this);
            if (v.IsFinished)
            {
                v.OnRemove(this, field);
                VolatileStatuses.Remove(v);
            }
        }

        CurrentAbility.OnTurnEnd(this);
        CurrentStatus?.OnTurnEnd(this);
        if (CurrentStatus?.IsFinished == true) CureStatus();

        SelectMove=null;//reset the move Selected
    }
    public void OnSwitchIn(Pokemon opponent,BattleField field)
    {
        CurrentStatus?.OnSwitchIn(this);
        CurrentAbility?.OnSwitchIn(this,opponent,field);
    }

    public void OnSwitchOut()
    {
        BattleStats.ResetStat();
    }

    public void CureStatusWithMethod()
    {
        if(CurrentStatus?.CanBeCured == true) CureStatus();
    }

    public void LearnMove(Move move){
        if(Moves.Count >= 4) throw new Exception ($"{Nickname} can't learn more than 4 moves!");
        if(!Species.LearnableMoves.Any(m => m.Name==move.Name)) throw new Exception ($"{Nickname} can't learn the move {move.Name}!");
        Moves.Add(move);
    }

    public void ReplaceMove(Move oldMove, Move newMove){
        if(!Moves.Contains(oldMove)) throw new Exception ($"{Nickname} doesen't know the move {oldMove.Name}!");
        if(!Species.LearnableMoves.Any(m => m.Name==newMove.Name)) throw new Exception ($"{Nickname} can't learn the move {newMove.Name}!");
        Moves.Remove(oldMove);
        LearnMove(newMove);
    }

    public bool IsType(PokemonType type) => Species.Type1 == type || Species .Type2 == type;

    public void TakeDamage(int damage){
        if (damage < 0) damage = 0;
        int before = Pv;
        Pv -= damage;
        if(Pv < 0) Pv = 0;
        if (Pv != before) BattleEvents.RaiseStateChanged();
    }

    public void Heal(int heal){
        if (heal < 0) heal = 0;
        int before = Pv;
        Pv += heal;
        if(Pv > MaxPv) Pv = MaxPv;
        if (Pv != before) BattleEvents.RaiseStateChanged();
    }

    public void HealFull()
    {
        int before = Pv;
        Pv = MaxPv;
        if (Pv != before) BattleEvents.RaiseStateChanged();
    }

    public bool HasAnyMoveWithPP()
    {
        return Moves.Any(m => m.HasPP);
    }
}