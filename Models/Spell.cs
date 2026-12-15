namespace MagicPoker.Models;
using MagicPoker.Interface;
public class Spell
{
    public string Name{get;set;}
    public IHandEvaluator? SpellHandEvaluator{get;set;}
    public ICalculationOfCoins? SpellCalculationOfCoins{get;set;}
}
