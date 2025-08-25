// Poker Game Nhiều người chơi 
using System;
using System.Collections.Generic;
using System.Linq;

public class Card
{
    public string Rank { get; set; }// lay va gan gia tri cua rank
    public string Suit { get; set; }// lay va gan gia tri cua suit


    public Card(string rank, string suit)// khoi tao gia tri cho rank va suit(ham constructor)
    {
        Rank = rank;
        Suit = suit;
    }

    public override string ToString()//phuong thuc hien thi gia tri cua card   (ovverride de ghi de phuong thuc toString mac dinh)
    {
        return $"{Rank}{Suit}";
    }

    public int GetRankValue()// phuong thuc tra ve gia tri cua rank de so sanh
    {
        string[] rankOrder = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A" };
        return Array.IndexOf(rankOrder, Rank);//tra ve chi so cua rank trong mang rankOrder
    }


}

public class Deck// lop danh bai
{
    private List<Card> cards;// danh sach cac la bai trong deck
    private static readonly string[] Suits = { "♠", "♥", "♦", "♣" };// cac loai boi
    private static readonly string[] Ranks = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A" };// cac gia tri cua la bai


    public Deck()// khoi tao deck
    {
        cards = new List<Card>();// khoi tao danh sach la bai
        foreach (var suit in Suits)
            foreach (var rank in Ranks)
                cards.Add(new Card(rank, suit));// them moi la bai vao danh sach
    }

    public void Shuffle()
    {
        Random rng = new Random();// tao doi tuong random
        cards = cards.OrderBy(c => rng.Next()).ToList();// xap xep lai danh sach la bai mot cach ngau nhien roi chuyen doi ve danh sach
    }

    public Card Draw()// phuong thuc rut mot la bai tu danh sach
    {
        Card top = cards[0];// lay la bai dau tien  
        cards.RemoveAt(0);// xoa la bai dau tien khoi danh sach
        return top;// tra ve la bai vua lay
    }


}

public class Player
{
    public string Name { get; set; }// ten nguoi choi
    public List<Card> HoleCards { get; set; }// la bai rieng cua nguoi choi
    public int Chips { get; set; } = 100;// so luong chips cua nguoi choi
    public bool Folded { get; set; } = false;// trang thai nguoi choi co bo bai hay khong


    public Player(string name)
    {
        Name = name;
        HoleCards = new List<Card>();// khoi tao danh sach la bai rieng
    }

    public void AddCard(Card card)// phuong thuc them la bai vao danh sach la bai rieng
    {
        HoleCards.Add(card);
    }

    public void ShowCards(bool showAll = true)// phuong thuc hien thi la bai cua nguoi choi
    {
        Console.Write($"{Name}: ");
        if (Folded)
        {
            Console.WriteLine("(Đã bỏ bài)");
            return;
        }
        if (showAll)
        {
            foreach (var card in HoleCards)
                Console.Write($"{card} ");
        }
        else
        {
            Console.Write("?? ");// an la bai
            if (HoleCards.Count > 1) Console.Write("" + HoleCards[1] + "");// hien thi la bai thu hai
        }
        Console.WriteLine();
    }

    public int EvaluateHand(List<Card> communityCards)// phuong thuc danh gia tay bai cua nguoi choi
    {
        var allCards = HoleCards.Concat(communityCards).ToList();// ket hop la bai rieng va la bai chung(bai tay va bai chung)
        if (allCards.Count < 5) return 0;// neu tong so la bai nho hon 5 thi tra ve 0
        var grouped = allCards.GroupBy(c => c.Rank)
                               .OrderByDescending(g => g.Count())
                               .ThenByDescending(g => g.First().GetRankValue())
                               .ToList();// gom cac la bai theo rank, sap xep giam dan theo so luong va gia tri rank(gom cac la bai cung rank vao nhom,)
                                         // moi nhom dem so luong la bai trong nhom va sap xep giam dan theo so luong va gia tri rank,)
                                         //neu bang nhau thi sap xep theo gia tri rank giam dan,lay gia tri dau tien cua moi nhom)
                                         // (g.First()) de so sanh)
                                         // sau do chuyen doi ve danh sac)

        if (grouped[0].Count() == 4) return 7; // Tứ quý(neu co 4 la bai cung rank)
        if (grouped[0].Count() == 3 && grouped.Count > 1 && grouped[1].Count() >= 2) return 6; // Cù lũ(neu co 3 la bai cung rank va it nhat 2 la bai cung rank khac)
        if (IsFlush(allCards)) return 5; // Thùng, neu la bai cung chat
        if (IsStraight(allCards)) return 4; // Sảnh,neu la bai lien tiep
        if (grouped[0].Count() == 3) return 3; // Sám(neu co 3 la bai cung rank)
        if (grouped[0].Count() == 2 && grouped.Count > 1 && grouped[1].Count() == 2) return 2; // Hai đôi(neu co 2 la bai cung rank va it nhat 2 la bai cung rank khac)
        if (grouped[0].Count() == 2) return 1; // Một đôi(neu co 2 la bai cung rank)
        return 0; // Bài cao(khong co gi dac biet)
    }

    private bool IsFlush(List<Card> cards)// phuong thuc kiem tra xem co phai la bai cung chat hay khong
    {
        return cards.GroupBy(c => c.Suit).Any(g => g.Count() >= 5);// gom cac la bai theo chat, neu co nhom nao co so luong lon hon hoac bang 5 thi tra ve true 
    }

    private bool IsStraight(List<Card> cards)// phuong thuc kiem tra xem co phai la bai lien tiep hay khong
    {
        var ranks = cards.Select(c => c.GetRankValue()).Distinct().OrderBy(v => v).ToList();// lay gia tri rank, loai bo trung lap, sap xep tang dan va chuyen doi ve danh sach
        for (int i = 0; i <= ranks.Count - 5; i++)// duyet qua danh sach(-5 vi tri cuoi de tranh vuot qua gioi han)
        {
            if (ranks[i + 4] - ranks[i] == 4) return true;// neu co 5 la bai lien tiep thi tra ve true
        }
        return ranks.Contains(0) && ranks.Contains(1) && ranks.Contains(2) && ranks.Contains(3) && ranks.Contains(12);// kiem tra truong hop A-2-3-4-5
    }


}

public class Program
{
    static void BettingRound(List<Player> players, ref int pot, ref int currentBet, List<Card> communityCards)// phuong thuc cho vong cuoc
    {
        foreach (var player in players)
        {
            if (player.Folded || player.Chips <= 0) continue;// neu nguoi choi da bo bai hoac het chips thi bo qua


            Console.WriteLine($"{player.Name} - Chips: {player.Chips}, Pot: {pot}, Current Bet: {currentBet}");// hien thi thong tin nguoi choi, pot va cuoc hien tai

            string action;// bien luu hanh dong cua nguoi choi
            if (player.Name == "Máy") // AI đơn giản
            {
                int handStrength = player.EvaluateHand(communityCards);
                Console.WriteLine($"[Máy đánh giá tay bài]: {handStrength}");

                if (communityCards.Count == 0) // Pre-Flop logic
                {
                    // Đánh giá dựa trên lá bài tẩy (hole cards)
                    var ranks = player.HoleCards.Select(c => c.GetRankValue()).OrderBy(v => v).ToList();
                    if (ranks[0] == ranks[1]) // Đôi
                        action = "raise";
                    else if (ranks.Max() >= 10) // Có A, K, Q, J hoặc 10
                        action = "call";
                    else
                        action = "check";
                }
                else // Post-Flop logic (Flop, Turn, River)
                {
                    if (handStrength >= 4)
                        action = "raise";
                    else if (handStrength >= 1)
                        action = "call";
                    else
                        action = "fold";
                }

                Console.WriteLine($"[Máy chọn]: {action}");
            }
            else
            {
                Console.Write("Chọn hành động (fold, check, call, raise, allin): ");
                action = Console.ReadLine().Trim().ToLower();
            }


            switch (action)
            {
                case "fold":
                    player.Folded = true;
                    break;
                case "check":
                    if (currentBet > 0)// neu cuoc hien tai lon hon 0 thi khong the check
                        Console.WriteLine("Không thể check, phải call hoặc fold.");
                    break;
                case "call":// neu nguoi choi chon call
                    int callAmount = currentBet;
                    if (player.Chips < callAmount) callAmount = player.Chips; // neu so chips nho hon cuoc hien tai thi call bang so chips con lai      
                    player.Chips -= callAmount;
                    pot += callAmount;
                    break;
                case "raise":
                    int raiseAmount = Math.Min(10, player.Chips);// nguoi choi chi co the raise toi da 10 hoac so chips con lai
                    currentBet += raiseAmount;
                    player.Chips -= currentBet;
                    pot += currentBet;
                    break;
                case "allin":
                    pot += player.Chips;
                    currentBet = Math.Max(currentBet, player.Chips);
                    player.Chips = 0;
                    break;
                default:
                    Console.WriteLine("Hành động không hợp lệ.");
                    break;
            }
        }
    }

    public static void Main(string[] args)
    {
        Deck deck = new Deck();// tao mot bo bai moi
        deck.Shuffle();// xap xep lai deck

        List<Player> players = new List<Player>();
        players.Add(new Player("Bạn"));
        players.Add(new Player("Máy"));

        foreach (var player in players)
        {
            player.AddCard(deck.Draw());// rut 2 la bai cho moi nguoi choi
            player.AddCard(deck.Draw());// rut 2 la bai cho moi nguoi choi
        }

        List<Card> communityCards = new List<Card>();
        int pot = 0;
        int currentBet = 0;

        Console.WriteLine("\n=== Pre-Flop ===\n");
        foreach (var player in players)
        {
            player.ShowCards(player.Name == "Bạn");
        }

        BettingRound(players, ref pot, ref currentBet, communityCards);

        // Flop
        for (int i = 0; i < 3; i++)
            communityCards.Add(deck.Draw());
        Console.WriteLine("\nBài chung (Flop): " + string.Join(" ", communityCards));
        currentBet = 0;
        BettingRound(players, ref pot, ref currentBet, communityCards);

        // Turn
        communityCards.Add(deck.Draw());
        Console.WriteLine("\nBài chung (Turn): " + string.Join(" ", communityCards));
        currentBet = 0;
        BettingRound(players, ref pot, ref currentBet, communityCards);

        // River
        communityCards.Add(deck.Draw());
        Console.WriteLine("\nBài chung (River): " + string.Join(" ", communityCards));
        currentBet = 0;
        BettingRound(players, ref pot, ref currentBet, communityCards);

        Console.WriteLine("\n=== Kết quả ===");
        int bestScore = -1;
        List<Player> winners = new List<Player>();

        foreach (var player in players)
        {
            if (player.Folded) continue;
            int score = player.EvaluateHand(communityCards);
            if (score > bestScore)
            {
                bestScore = score;
                winners = new List<Player> { player };
            }
            else if (score == bestScore)
            {
                winners.Add(player);
            }
        }

        if (winners.Count == 1)
        {
            Console.WriteLine($"{winners[0].Name} thắng với tay mạnh nhất và giành {pot} chips!");
            winners[0].Chips += pot;
        }
        else
        {
            Console.WriteLine("Hòa giữa: " + string.Join(", ", winners.Select(w => w.Name)));
            int share = pot / winners.Count;
            foreach (var w in winners) w.Chips += share;
        }

        Console.WriteLine("\nKết thúc ván bài!\n");
    }


}