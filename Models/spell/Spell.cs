namespace MagicPoker.Models.spell;
using MagicPoker.Interface;
public class Spell
{
    public string Name{get;set;}
    public IHandEvaluator? SpellHandEvaluator{get;set;}
    public ICalculationOfCoins? SpellCalculationOfCoins{get;set;}
    
    public static void GiveSpellToPlayer(Player player,List<Spell> spells)
    {
        var indexSpell=Random.Shared.Next(0,spells.Count);
        int slotIndex = Array.FindIndex(player.MagicSpells, spell => spell == null);
        player.MagicSpells[slotIndex]=spells[indexSpell];
    }
}
