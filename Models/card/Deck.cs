namespace MagicPoker.Models.card;

public class Deck
{
    public static List<Card> GeneralDeckCard()
    {
        var listCards=new List<Card>();
        for(int i=2;i<=14;i++)//car l'As va valoir à la fois 1 et 14
        {
            for(int j=1;j<5;j++)
            {
                listCards.Add(new Card(i,(TypeCard)j));
            }
        }
        listCards=listCards.OrderBy(c=>Random.Shared.Next()).ToList();
        return listCards;
    }
    public static void GiveCardsStart(List<Player>allPlayers,List<Card> listGeneralCards)
    {
        GiveCard(allPlayers,listGeneralCards,0);
        GiveCard(allPlayers,listGeneralCards,1);
    }
    public static void GiveCard(List<Player>allPlayers,List<Card> listGeneralCards,int indexDeck)
    {
        foreach(Player player in allPlayers)
        {
            Card card=listGeneralCards.First();
            listGeneralCards.RemoveAt(0);
            player.Deck[indexDeck]=card;
        }
    }
    public static void GiveCardOnTable(int handTour,List<Card> generalDeckCards,List<Card>cardsOnTable)
    {
        if(handTour==2)
            {
                for(int i=0;i<3;i++)
                {
                    var card=TakeCard(generalDeckCards);
                    cardsOnTable.Add(card);
                }
            }
            else if(handTour>2&&handTour<5)
            {
                var card=TakeCard(generalDeckCards);
                cardsOnTable.Add(card);
            }
    }
    public static Card TakeCard(List<Card> listCards)
    {
        var card=listCards[0];
        listCards.RemoveAt(0);
        return card;
    }
}
