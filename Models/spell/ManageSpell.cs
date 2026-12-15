namespace MagicPoker.Models.spell;

public class ManageSpell
{
    static public void GiveSpellToPlayers(List<Player> allPlayers,List<Spell>allSpells)
    {
        foreach(Player player in allPlayers)
        {
            int enoughSpace=Array.FindIndex(player.MagicSpells, spell => spell == null);
            if(enoughSpace>-1)
            {
                Spell.GiveSpellToPlayers(player,allSpells);
            }
            else
                continue;
        }
    }
}
