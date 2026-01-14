/*
CAP - Unit 01 - Block __ - Classes Practice
Pair Programming Lab: Arcade Card Simulator
Names: ______________________  ______________________  (______________________)

Instructions:
- Complete each TODO in order.
- Run the program after EVERY small change.
- Keep methods small and focused (do one thing).
- Prefer private fields + public properties (encapsulation).
- Do NOT delete the test code. Make your classes pass the tests.

Roles (switch halfway)

Driver: types, runs the code, shares screen/keyboard
Navigator: reads instructions, watches for mistakes, explains “why”

(Optional 3rd) Coach: checks requirements, tests edge cases, keeps time

Timeline (70 minutes total)
0–5 min: Assign roles, create project, run once (expect failures).
5–20 min: Part A (ArcadeCard basics) + run tests.
20–35 min: Part B (ArcadeCard behaviors) + run tests.
35 min: Switch Driver/Navigator.
35–55 min: Part C (ArcadeGame + playing) + run tests.
55–65 min: Part D (Prize + redemption) + run tests.
65–70 min: Part E (polish + reflection) + final run + push to GitHub.

Each person will turn in a complete copy. Make sure all work is present for both students.
When finished turn this in on GitHub and Canvas.

This portion is worth 15 points.
*/

using System.Runtime.CompilerServices;

using System;

namespace _02_Assignment
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n=== Arcade Card Simulator Lab ===\n");

            // Run the tests. You should NOT edit the tests.
            // TODO: Make these tests pass by completing the classes below.
            RunAllTests();

            Console.WriteLine("\nAll tests ran. If you see no FAIL messages, you're done.\n");
        }

        // ============================================================
        // TESTS (DO NOT EDIT)
        // ============================================================

        static void RunAllTests()
        {
            Test_ArcadeCard_Constructor_And_Properties();
            Test_ArcadeCard_LoadCredits_And_AddTickets();
            Test_ArcadeCard_PlayGame_Success_And_Fail();
            Test_ArcadeCard_Deactivate_BlocksActions();
            Test_ArcadeGame_Basics();
            Test_Prize_Redemption_Success_And_Fail();
        }

        static void Test_ArcadeCard_Constructor_And_Properties()
        {
            Console.WriteLine("TEST: ArcadeCard constructor + properties");

            int before = ArcadeCard.TotalCardsIssued;

            ArcadeCard card = new ArcadeCard("A100");

            AssertEqual("A100", card.CardId, "CardId should match constructor input");
            AssertEqual(0, card.Credits, "New card Credits should start at 0");
            AssertEqual(0, card.Tickets, "New card Tickets should start at 0");
            AssertEqual(true, card.IsActive, "New card should be active");

            AssertEqual(before + 1, ArcadeCard.TotalCardsIssued, "TotalCardsIssued should increment");

            Console.WriteLine("  PASS\n");
        }

        static void Test_ArcadeCard_LoadCredits_And_AddTickets()
        {
            Console.WriteLine("TEST: ArcadeCard LoadCredits + AddTickets");

            ArcadeCard card = new ArcadeCard("A200");

            card.LoadCredits(20);
            AssertEqual(20, card.Credits, "Credits should increase after LoadCredits");

            card.AddTickets(50);
            AssertEqual(50, card.Tickets, "Tickets should increase after AddTickets");

            card.LoadCredits(-10);
            AssertEqual(20, card.Credits, "Credits should not change for negative LoadCredits");

            card.AddTickets(-999);
            AssertEqual(50, card.Tickets, "Tickets should not change for negative AddTickets");

            Console.WriteLine("  PASS\n");
        }

        static void Test_ArcadeCard_PlayGame_Success_And_Fail()
        {
            Console.WriteLine("TEST: ArcadeCard PlayGame success/fail");

            ArcadeCard card = new ArcadeCard("A300");
            card.LoadCredits(10);

            ArcadeGame skeeBall = new ArcadeGame("Skee Ball", creditCost: 3, ticketPayout: 10);

            bool played1 = card.TryPlayGame(skeeBall);
            AssertEqual(true, played1, "TryPlayGame should return true when enough credits");
            AssertEqual(7, card.Credits, "Credits should decrease by game cost");
            AssertEqual(10, card.Tickets, "Tickets should increase by game payout");

            bool played2 = card.TryPlayGame(skeeBall);
            AssertEqual(true, played2, "TryPlayGame should return true on second play");
            AssertEqual(4, card.Credits, "Credits should be 4 after second play");
            AssertEqual(20, card.Tickets, "Tickets should be 20 after second play");

            bool played3 = card.TryPlayGame(skeeBall);
            AssertEqual(true, played3, "TryPlayGame should return true on third play");
            AssertEqual(1, card.Credits, "Credits should be 1 after third play");
            AssertEqual(30, card.Tickets, "Tickets should be 30 after third play");

            // Now should fail (only 1 credit left, cost is 3)
            bool played4 = card.TryPlayGame(skeeBall);
            AssertEqual(false, played4, "TryPlayGame should return false when NOT enough credits");
            AssertEqual(1, card.Credits, "Credits should NOT change on failed play");
            AssertEqual(30, card.Tickets, "Tickets should NOT change on failed play");

            Console.WriteLine("  PASS\n");
        }

        static void Test_ArcadeCard_Deactivate_BlocksActions()
        {
            Console.WriteLine("TEST: Deactivate blocks actions");

            ArcadeCard card = new ArcadeCard("A400");
            card.LoadCredits(10);
            card.AddTickets(10);

            card.Deactivate();

            card.LoadCredits(999);
            card.AddTickets(999);

            ArcadeGame game = new ArcadeGame("Dance Dance", creditCost: 2, ticketPayout: 5);
            bool played = card.TryPlayGame(game);

            AssertEqual(false, played, "TryPlayGame should return false when card is inactive");
            AssertEqual(10, card.Credits, "Credits should not change when inactive");
            AssertEqual(10, card.Tickets, "Tickets should not change when inactive");

            Console.WriteLine("  PASS\n");
        }

        static void Test_ArcadeGame_Basics()
        {
            Console.WriteLine("TEST: ArcadeGame basics");

            ArcadeGame game = new ArcadeGame("Claw Machine", creditCost: 4, ticketPayout: 1);

            AssertEqual("Claw Machine", game.Name, "Game name should match");
            AssertEqual(4, game.CreditCost, "CreditCost should match");
            AssertEqual(1, game.TicketPayout, "TicketPayout should match");

            Console.WriteLine("  PASS\n");
        }

        static void Test_Prize_Redemption_Success_And_Fail()
        {
            Console.WriteLine("TEST: Prize redemption success/fail");

            ArcadeCard card = new ArcadeCard("A500");
            card.AddTickets(60);

            Prize gummyWorms = new Prize("Gummy Worms", ticketCost: 25, quantity: 2);

            bool redeemed1 = gummyWorms.TryRedeem(card);
            AssertEqual(true, redeemed1, "First redeem should succeed");
            AssertEqual(35, card.Tickets, "Tickets should decrease by prize cost");
            AssertEqual(1, gummyWorms.Quantity, "Prize quantity should decrease");

            bool redeemed2 = gummyWorms.TryRedeem(card);
            AssertEqual(true, redeemed2, "Second redeem should succeed");
            AssertEqual(10, card.Tickets, "Tickets should be 10 after second redeem");
            AssertEqual(0, gummyWorms.Quantity, "Prize quantity should be 0 after second redeem");

            bool redeemed3 = gummyWorms.TryRedeem(card);
            AssertEqual(false, redeemed3, "Redeem should fail when prize is out of stock");
            AssertEqual(10, card.Tickets, "Tickets should not change on failed redeem");
            AssertEqual(0, gummyWorms.Quantity, "Quantity should remain 0");

            Prize bigBear = new Prize("Big Teddy Bear", ticketCost: 200, quantity: 5);
            bool redeemed4 = bigBear.TryRedeem(card);
            AssertEqual(false, redeemed4, "Redeem should fail when not enough tickets");
            AssertEqual(10, card.Tickets, "Tickets should not change when not enough tickets");
            AssertEqual(5, bigBear.Quantity, "Quantity should not change on failed redeem");

            Console.WriteLine("  PASS\n");
        }

        static void AssertEqual<T>(T expected, T actual, string message)
        {
            if (!Equals(expected, actual))
            {
                Console.WriteLine($"  FAIL: {message}");
                Console.WriteLine($"        Expected: {expected}");
                Console.WriteLine($"        Actual:   {actual}\n");
            }
        }
    }

    // ============================================================
    // PART A: ArcadeCard (Fields, Constructor, Properties)
    // ============================================================
    public class ArcadeCard
    {
        private string cardID;
        private int credits;
        private int tickets;
        private bool isActive;

        public static int TotalCardsIssued { get; private set; }

        public string CardId => cardID;
        public int Credits => credits;
        public int Tickets => tickets;
        public bool IsActive => isActive;

        public ArcadeCard(string cardId)
        {
            cardID = cardId;
            credits = 0;
            tickets = 0;
            isActive = true;

            TotalCardsIssued++;
        }

        // ============================================================
        // PART B: ArcadeCard Behaviors (Load, Tickets, Deactivate)
        // ============================================================

        public void LoadCredits(int amount)
        {
            if (!isActive) return;

            if (amount <= 0) return;

            credits += amount;
        }

        public void AddTickets(int amount)
        {
            if (!isActive) return;

            if (amount <= 0) return;

            tickets += amount;
        }

        public void Deactivate()
        {
            isActive = false;
        }

        // ============================================================
        // PART C: ArcadeCard + ArcadeGame interaction
        // ============================================================

        public bool TryPlayGame(ArcadeGame game)
        {
            if (!isActive) return false;

            if (game == null) return false;

            if (credits < game.CreditCost) return false;

   
            credits -= game.CreditCost;
            tickets += game.TicketPayout;
            return true;
        }

        internal bool TrySpendTickets(int amount)
        {
            // amount < 0 is invalid
            if (amount < 0) return false;

            if (!isActive) return false;

            if (amount == 0) return true;

            if (tickets < amount) return false;

            tickets -= amount;
            return true;
        }

        // ============================================================
        // PART E: Polish (Optional but recommended)
        // ============================================================

        public override string ToString()
        {
            // Return a nice string like:
            // "Card A100 | Credits: 12 | Tickets: 40 | Active: True"
            return $"Card {cardID} | Credits: {credits} | Tickets: {tickets} | Active: {isActive}";
        }
    }

    // ============================================================
    // PART C: ArcadeGame (Simple class)
    // ============================================================
    public class ArcadeGame
    {
        private string name;
        private int creditCost;
        private int ticketPayout;

        public string Name => name;
        public int CreditCost => creditCost;
        public int TicketPayout => ticketPayout;

        public ArcadeGame(string name, int creditCost, int ticketPayout)
        {
            this.creditCost = creditCost < 0 ? 0 : creditCost;

            this.ticketPayout = ticketPayout < 0 ? 0 : ticketPayout;

            if (string.IsNullOrWhiteSpace(name))
            {
                this.name = "Unnamed Game";
            }
            else
            {
                this.name = name;
            }
        }

        public override string ToString()
        {
            return $"{Name} (Cost: {CreditCost}, Payout: {TicketPayout})";
        }
    }

    // ============================================================
    // PART D: Prize (Redeem tickets for prizes)
    // ============================================================
    public class Prize
    {
        private string name;
        private int ticketCost;
        private int quantity;

        public string Name => name;
        public int TicketCost => ticketCost;
        public int Quantity => quantity;

        public Prize(string name, int ticketCost, int quantity)
        {

            this.ticketCost = ticketCost < 0 ? 0 : ticketCost;
            this.quantity = quantity < 0 ? 0 : quantity;
            this.name = string.IsNullOrWhiteSpace(name) ? "Unnamed Prize" : name;
        }

        public bool TryRedeem(ArcadeCard card)
        {
            if (card == null) return false;

            if (quantity <= 0) return false;

            if (!card.IsActive) return false;

            if (card.Tickets < ticketCost) return false;

      
            bool spent = card.TrySpendTickets(ticketCost);
            if (!spent) return false; 

            quantity--;
            return true;
        }

        public override string ToString()
        {
            return $"{Name} (Cost: {TicketCost} tickets, Qty: {Quantity})";
        }
    }
}

/*
PART E: Reflection (answer in COMMENTS)
------------------------------------------------------------
1) What is one advantage of making fields private and using properties?

// One advantage is encapsulation: keeping fields private prevents external
// code from putting the object into an invalid state and allows the class
// to control how data is accessed or changed (validation, computed values, etc).

2) In your own words: what does it mean for a method to have a "side effect"?

// A side effect is when a method changes state outside of its local scope
// (like modifying object fields, global variables, I/O, or database) rather
// than only computing and returning a value.

3) Where did you do input validation in this lab (name one place)? Why?

// Example: In the ArcadeGame constructor I validated creditCost and
// ticketPayout to be non-negative (treating negatives as zero) to avoid
// storing invalid negative costs or payouts which would break game logic.
*/