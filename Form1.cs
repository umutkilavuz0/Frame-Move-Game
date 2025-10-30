namespace FrameGame
{
    public partial class Form1 : Form
    {
        private bool up, down, left, right; // Tuþ durumlarý
        private int speed = 6;
        private List<Color> colors = new List<Color>();

        public Form1()
        {

            InitializeComponent();
            CenterPlayer();
            Controls.Add(player);
            Loop.Start();
        }
        private void CenterPlayer()
        {
            player.Location = new Point(
                (ClientSize.Width - player.Width) / 2,
                (ClientSize.Height - player.Height) / 2
            );
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Loop_Tick(object sender, EventArgs e)
        {
            int dx = 0, dy = 0;
            if (left) dx -= speed;
            if (right) dx += speed;
            if (up) dy -= speed;
            if (down) dy += speed;

            // Yeni konum önerisi
            int newX = player.Left + dx;
            int newY = player.Top + dy;

            // Sýnýr (form dýþýna çýkma)
            newX = Math.Max(0, Math.Min(ClientSize.Width - player.Width, newX)); // BURANIN MANTIÐI ÇOK ÖNEMLÝ
            newY = Math.Max(0, Math.Min(ClientSize.Height - player.Height, newY));

            player.Location = new Point(newX, newY);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) left = true;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) right = true;
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W) up = true;
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S) down = true;
            Random r = new Random();
            int a = r.Next(0,5);
            if (e.KeyCode == Keys.R)
            {
                colors.Add(Color.Red);
                colors.Add(Color.Green);
                colors.Add(Color.Blue);
                colors.Add(Color.Yellow);
                colors.Add(Color.Purple);
                colors.Add(Color.Orange);
                player.BackColor = colors[a];
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) left = false;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) right = false;
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W) up = false;
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S) down = false;

        }
    }
}
