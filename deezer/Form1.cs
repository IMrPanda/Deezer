namespace deezer
{
    public partial class DEEZER : Form
    {
        int initialHeight;
        int initialBottom;

        public DEEZER()
        {
            InitializeComponent();

            initialHeight = mainpanel.Height;
            initialBottom = mainpanel.Bottom;

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            var random = new Random();

            panel1.Height = random.Next(0, initialHeight);
            panel2.Height = random.Next(0, initialHeight);
            panel3.Height = random.Next(0, initialHeight);
            panel4.Height = random.Next(0, initialHeight);
            panel5.Height = random.Next(0, initialHeight);
            panel6.Height = random.Next(0, initialHeight);
            panel7.Height = random.Next(0, initialHeight);



        }
    }
}
