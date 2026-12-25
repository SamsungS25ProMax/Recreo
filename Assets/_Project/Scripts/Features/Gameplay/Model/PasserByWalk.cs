namespace Recreo.Gameplay
{
    /// One walk of the careless passer-by past the screen (D120), as a position along it: in from one side, out at the
    /// other, and where on the way each throw begins. Plain C#, so the rules are tested.
    public class PasserByWalk
    {
        // The throws begin between these shares of the half screen, along the way they walk.
        const float FirstThrow = -0.6f, LastThrow = 0.5f;

        float edge, halfScreen;
        int throws, begun;

        public bool Walking { get; private set; }
        public float X { get; private set; }
        /// 1 = walking right, -1 = walking left.
        public int Direction { get; private set; } = 1;

        /// edge: how far from the middle they are out of sight.
        public void Start(int direction, float edge, float halfScreen, int throws)
        {
            Direction = direction;
            this.edge = edge;
            this.halfScreen = halfScreen;
            this.throws = throws;
            begun = 0;
            X = -direction * edge;
            Walking = true;
        }

        /// speed: pixels a second. True when a throw begins now (at most one per tick).
        public bool Tick(float seconds, float speed)
        {
            if (!Walking) return false;

            X += Direction * speed * seconds;
            if (begun < throws)
            {
                var share = throws > 1 ? FirstThrow + (LastThrow - FirstThrow) * begun / (throws - 1) : (FirstThrow + LastThrow) * 0.5f;
                if (Direction * X < share * halfScreen) return false;
                begun++;
                return true;
            }
            if (Direction * X >= edge) Walking = false;
            return false;
        }

        public void Reset() => Walking = false;
    }
}
